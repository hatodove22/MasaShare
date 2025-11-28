# MasaShare Unity Scenes and OSC Integration Guide

このリポジトリは、Oculus Interaction と uOSC を組み合わせて、掴み操作・変形・液体表現などを制御する複数のデモシーンを含む Unity
プロジェクトです。シーン間で共有される OSC 入出力や操作スクリプトの役割を整理し、すぐに拡張できるようにまとめました。

## プロジェクト構成

- `Assets/` … すべてのシーン、スクリプト、マテリアルを格納。主要スクリプトはルート直下に配置されています。
- `Packages/` … 依存パッケージ。`uOSC` による OSC 通信や Oculus Interaction 関連を利用しています。
- `ProjectSettings/EditorBuildSettings.asset` … ビルドに含めるシーン設定。`Assets/ForAccess.unity` がデフォルトで有効です。

## シーン一覧

`ProjectSettings/EditorBuildSettings.asset` では以下のシーンが登録されています。ビルド対象はチェックボックスの有効/無効で切り替え
られます。

- `Assets/ForAccess.unity` — デフォルトで有効になっているシーン。ハードウェア入力と掴み挙動のデモに利用します。
- `Assets/DemoSceneforHapticSymposium.unity` — ハプティック展示用のデモシーン。
- `Assets/DemoForISMAR25.unity` — ISMAR 用デモシーン。

上記以外にも `Assets/ShapeSwitchingViaOSC.unity` など複数の .unity ファイルが `Assets/` 直下に置かれています。必要に応じて `File
 > Build Settings...` からシーンを追加・有効化してください。

### シーン構成とビルド時の注意

- 実験シーン（`DeformableObjects.unity`、`ShapeSwitchingViaOSC.unity` など）は **互いに独立** しているため、ビルド対象を切り替える際
  は `ProjectSettings/EditorBuildSettings.asset` のチェック状態を必ず見直してください。チェック漏れで不要なシーンが含まれると OSC
  アドレス競合が発生するケースがあります。
- `ForAccess.unity` と `DemoForISMAR25.unity` では同名のコンポーネントを共有しているため、設定変更を行うと両方に影響します。Prefab
  化されているオブジェクトを変更する際は、差分を把握しながら Apply/Override を確認してください。
- シーンを追加するときは `OSCManager` を Hierarchy に 1 つだけ配置し、重複生成でポート使用エラーが出ないようにしてください。

## OSC 通信基盤

### OSCManager
- uOSC のクライアント/サーバーをラップし、シングルトンとして全シーンから参照します。
- `DataReceived` イベント経由で受信データを配信し、`SendData` でアドレスと値を送信します。
- シーン間でポート設定を統一したい場合は、Prefab 化した `OSCManager` のポート番号を編集して Apply してください。

### 送受信ユーティリティ
- `SendGrabPropertiesWithOSC` — 親指・人差し指・中指・柔らかさの値を `/right/thumb` などのアドレスに送信。掴み開始・終了でそれぞれ
  専用メソッドを呼び出します。
- `AssignGrabPropertiesFromOSC` — `/tactile/thumb` など指定アドレスの値を `SendGrabPropertiesWithOSC` の各プロパティに反映します。
- `FinishIntroduction` — `A` キー入力で `/data/start/` に 1 を送信する簡易トリガーです。
- `SliderController` — アクティブな UI スライダーを矢印キーで操作し、スペース/↓キーで `/data/start/` に値を送信します。
- `OSCSelector` — 実験条件に応じて送信先アドレス（例: `/controller/input`）を切り替えます。複数のボタン UI から同じ `OSCManager`
  を共有させる際に便利です。

#### OSC メッセージの流れ（概略）

```mermaid
flowchart LR
  Input[外部デバイス/キーボード] -->|/right/ft, /tactile/*| OSCManager
  OSCManager -->|DataReceived| GrabWithKeyboard
  OSCManager -->|DataReceived| DeformByForce
  OSCManager -->|DataReceived| DeformTilt
  OSCManager -->|DataReceived| TiltManager
  OSCManager -->|DataReceived| AssignGrabPropertiesFromOSC
  GrabWithKeyboard -->|OnGrab/OnRelease| SendGrabPropertiesWithOSC
  AssignGrabPropertiesFromOSC -->|値の書き込み| SendGrabPropertiesWithOSC
  SendGrabPropertiesWithOSC -->|/right/thumb 等| OSCManager
```

## 掴み操作と形状切り替え

- `GrabWithKeyboard` — OSC で受け取った力 (`/right/ft`) やキーボード入力に応じて `HandGrabInteractor` に強制掴み/リリースを指示し、
  掴み中イベントを発火します。
- `ShapeSwitcher` — `GrabWithKeyboard.selectedShape` の変更に合わせて複数のプレハブをアクティブ切り替えします。UI から
  `UpdateSelectedShape` を呼べば選択更新できます。
- `ExperimentManager` — OSC アドレス `/controller/input` の値を `selectedShape` にセットし、`ShapeSwitcher` と同様にシーン内オブジェクト
  を切り替えます。
- `UpdateGrabValuesOnActive` — オブジェクトが有効化されたタイミングで掴み出力のデフォルト値（指角度・柔らかさ）を設定します。

#### 掴み処理の相互参照とイベント発火順

```mermaid
sequenceDiagram
  participant OSC as OSCManager
  participant Grab as GrabWithKeyboard
  participant Switch as ShapeSwitcher/ExperimentManager
  participant Sender as SendGrabPropertiesWithOSC

  Switch->>Grab: selectedShape をセット
  OSC-->>Grab: /right/ft
  Grab->>Grab: ForceSelect/ForceRelease
  Grab-->>Sender: OnGrab/OnRelease/OnGrabbing イベント
  Sender->>OSC: /right/thumb, /right/index, /right/middle, /right/k_softness
```

**改変時の注意**
- `GrabWithKeyboard` の `selectedShape` は `ShapeSwitcher` と `ExperimentManager` の双方から更新されるため、参照の循環を避けたい場合は
  どちらか片方に寄せるか、`UnityEvent` で一方向の通知にまとめてください。
- OnGrab/OnRelease に別の処理（エフェクト再生など）を追加する場合は、`SendGrabPropertiesWithOSC` の実行順がずれないよう
  `UnityEvent` の順序を確認してください。

## 力覚・変形制御

- `DeformByForce` — `/right/ft` の入力値をカーブ/スクォッシュ系デフォーマの `Factor` にマッピングして形状変形を連動させます。
- `DeformTilt` — 掴み中に `/right/ft` を角度値へ変換し、親指固定・人差し指/中指の角度を OSC 送信用プロパティとして更新します。
- `TiltManager` — ボトルモデルの傾きや重心位置に基づいて指角度を算出し、力センサー値 `/right/ft1_N` で柔らかさ・慣性・トルク
  補正を加算します。傾き 90° 以上でパーティクルを噴出する制御含みます。

**改変時の注意**
- `DeformByForce` は `Factor` を 0 〜 -0.5 にマッピングしています。値域を広げるとモデルが崩れる場合があるため、`inputMin/Max` と
  `factorMin/Max` のペアをセットで変更してください。
- `DeformTilt` の出力は `SendGrabPropertiesWithOSC` の `thumbValue/indexValue/middleValue` を直接更新します。別スクリプトから
  同じプロパティを触る場合は、最後に上書きする側を決めて順序を固定してください。
- `TiltManager` は力覚アドレス `/right/ft1_N` を前提にしています。別デバイスを接続する場合はアドレス文字列と値の単位変換を調整
  してください。

## コリジョンと接触検知

- `ChildCollisionDetector` — 子オブジェクトで衝突を検出し、接触法線の角度を親に報告します。
- `ChildCollisionChecker` — 子から報告された角度を補正して `SendGrabPropertiesWithOSC` の親指/人差し指/中指値に反映し、毎フレーム送
  信します。
- `FingerPositionController` — `/right/ft` の値を指の Rigidbody に力として加え、しきい値に応じて接触対象との `FixedJoint` を生成・破棄し
  ます。

**改変時の注意**
- `ChildCollisionChecker` は `SendGrabPropertiesWithOSC` への参照が必須です。別の送信先に変えたい場合は、`SendGrabPropertiesWithOSC`
  を差し替えるか、インターフェースを挟んで責務を分離してください。
- `FingerPositionController` のしきい値を変更すると、`GrabWithKeyboard` のしきい値と矛盾する場合があります。衝突検知と掴み判定の
  閾値をまとめて確認してください。

## ビジュアル・シェーダー関連

- `SimpleLiquidController` — ボトル液体シェーダーの波パラメータや色を更新し、Transform の移動/回転に応じて液面の揺れをシミュレー
  トします。

**改変時の注意**
- `SimpleLiquidController` は `Update` で直接シェーダープロパティを書き換えています。アニメーションやタイムラインと併用する場合は
  フレーム順を考慮し、必要なら LateUpdate に移動してください。

## 使い始めるには

1. Unity Hub でプロジェクトフォルダを開きます（Oculus Integration と uOSC を利用するため、対応バージョンの Unity を推奨）。
2. `ForAccess.unity` など目的のシーンを開き、`OSCManager` がシーンに含まれていることを確認してください。
3. OSC 入力が必要なコンポーネント（`GrabWithKeyboard` など）は `OSCManager` への参照が設定されているか確認し、実機のアドレスと一致
   するようアドレス文字列を調整します。
4. ハードウェア入力がない場合でも、各種スクリプトはキーボードで代替入力を受け付けます（例: `G/R` で掴み/リリース、`A` で開始信号、
   矢印キーでスライダー操作）。

## 拡張のヒント

- 新しい OSC メッセージに反応させたい場合は、`OSCManager.DataReceived` にハンドラを登録するスクリプトを追加し、必要に応じて既存の
  `SendGrabPropertiesWithOSC` プロパティを再利用すると、外部デバイス連携を最小限の改修で組み込めます。
- 形状を増やす場合は `GrabWithKeyboard.handGrabInteractable` と `ShapeSwitcher.gameObjects` のリストにプレハブを追加し、`selectedShape`
  を UI/OSC から切り替えるだけで制御できます。
- 指角度や柔らかさ計算のパイプラインは `UpdateGrabValuesOnActive` → `GrabWithKeyboard` → `SendGrabPropertiesWithOSC` の流れで完結する
  ため、新しい補正ロジックを挿入する場合はこの順序を意識すると副作用を減らせます。
- 実験条件を切り替える UI を増やすときは、`OSCSelector` を複製してアドレスセットを変えるだけで他のスクリプトに手を入れずに
  拡張できます。
