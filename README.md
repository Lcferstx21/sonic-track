# Sonic Track

Unity / C# で制作した、カメラ入力・画像認識・サウンド・Arduino 連携を組み合わせたインタラクティブメディア作品です。  
色と形をもつオブジェクトをカメラで認識し、認識結果に応じて UI、3D オブジェクト、音、外部デバイス入力を連動させます。

## 概要

Sonic Track は、実物の形状を使ってデジタル空間の反応を変化させるプロトタイプです。  
OpenCV for Unity を使ってリアルタイムにカメラ映像を処理し、三角形・円・四角形を検出します。検出された形状は Unity 上の UI 表示、3D オブジェクトの配置、サウンド再生、Arduino からの入力処理と連携します。

> Note: OpenCV for Unity はライセンスの関係でこのリポジトリには同梱していません。プロジェクトを実行する場合は、利用者側で OpenCV for Unity を導入してください。

## 採用担当者向けポイント

- Unity 2022.3 系と C# によるインタラクティブアプリケーション開発
- OpenCV を使ったリアルタイム画像処理
- Web カメラ入力、HSV 色空間、輪郭検出、トラッキング処理の実装
- Arduino / シリアル通信を使った外部デバイス連携
- UI、サウンド、3D オブジェクト、シーン遷移を組み合わせた体験設計

## デザイナー向けポイント

- 現実の入力を画面上の反応に変換する体験設計
- 形状認識に合わせた音とビジュアルのフィードバック
- 円弧状メニューやカメラ表示の ON/OFF など、操作に合わせた UI 実装
- プロトタイプ段階でも検証しやすいように、画面内デバッグ表示を用意

## 主な実装

### カメラ入力と画像処理

`CameraHandler.cs` で WebCamTexture から映像を取得し、画面中央をクロップして OpenCV の Mat に変換します。  
`ShapeDetector.cs` では HSV 色空間に変換した画像から色範囲ごとのマスクを作成し、輪郭の面積と中心点を使って形状を検出します。

### 形状トラッキング

`ShapeTracker.cs` で検出結果を最大 3 件まで保持し、UI テキストへ反映します。  
検出中の形状が一時的に見失われてもすぐに解除しないよう、ロック状態と lost frame count を使ってトラッキングを安定させています。

### 3D オブジェクトとサウンド連携

`ShapeManager.cs` で検出された形状に応じて Unity 上の 3D オブジェクトを生成・配置します。  
形状ごとに AudioSource を割り当て、認識されたタイミングで対応する音を再生します。

### Arduino / シリアル通信

`ArduinoManager.cs` と `GameController.cs` で Ardity の SerialController を利用し、Arduino からのメッセージを読み取ります。  
受信メッセージに応じて UI ボタンのクリック処理を呼び出し、キーボード入力から Arduino へメッセージを送信するデバッグ操作も用意しています。

## 技術スタック

- Unity 2022.3.19f1
- C#
- OpenCV for Unity
- Arduino / Ardity
- Universal Render Pipeline
- TextMesh Pro / Unity UI

## プロジェクト構成

```text
Assets/
  Scenes/                  Unity scenes
  script/                  Main gameplay and interaction scripts
    shapeScripts/          Camera, detection, and tracking logic
    serialAll/             Arduino / serial communication
  UInew0110/               UI assets and circular button controller
  Plugin/                  Third-party plugin assets
  Ardity/                  Serial communication plugin
Packages/
ProjectSettings/
```

## セットアップ

1. Unity Hub で Unity `2022.3.19f1` をインストールします。
2. このリポジトリを clone します。
3. OpenCV for Unity を導入します。
4. Unity Hub からプロジェクトフォルダを開きます。
5. 必要に応じてカメラと Arduino の接続設定を確認します。

```bash
git clone <repository-url>
```

## 補足

このリポジトリはポートフォリオ確認用に整理しています。Unity が自動生成する `Library/`、`Temp/`、`Logs/` などのローカルキャッシュ、およびライセンス管理が必要な第三者アセット本体は含めていません。
