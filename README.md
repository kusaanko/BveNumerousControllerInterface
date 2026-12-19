# BveNumerousControllerInterface

![C#](https://img.shields.io/badge/-C%23-512BD4?logo=csharp&style=for-the-badge)
![.NET Framework](https://img.shields.io/badge/-.NET%20Framework-512BD4?logo=.NET&style=for-the-badge)
![Supports BVE5](https://img.shields.io/badge/supports-Bve5-green?style=for-the-badge)
![Supports BVE6](https://img.shields.io/badge/supports-Bve6-orange?style=for-the-badge)
![Works with AtsEX](https://img.shields.io/badge/works%20with-AtsEX-68EDD1?style=for-the-badge)
![Release](https://img.shields.io/github/v/release/kusaanko/bvenumerouscontrollerinterface?style=for-the-badge)
![Downloads](https://img.shields.io/github/downloads/kusaanko/bvenumerouscontrollerinterface/total?style=for-the-badge)

BVE5、6 用のコントローラー入力プラグイン

BVE で様々なコントローラーを使えるようにするプラグインです。

Supported language is only Japanese now.

コントローラーごとに入力プラグインが不要になり、このプラグインだけであらゆるコントローラーが使えるようにするのが目標です。

コントローラーはマスコンタイプやボタンを押してノッチを操作するなどの様々な操作方法に対応します。

> [!WARNING]
> BveEX との連携機能はまだまだ不安定であり、手動でのインストールが必要です。[こちら](https://github.com/kusaanko/BveNCIBveExPlugin)をご覧ください。

# 対応コントローラー

| コントローラー                                         | テスト済み | ドライバー必須 | 状態                     |
| :----------------------------------------------------- | :--------- | :------------- | :----------------------- |
| TCPP-20001 電車で GO!コントローラー ワンハンドルタイプ | はい       | いいえ         | 力行 1 と 4 の判定が曖昧 |
| SLPH-00051 電車で GO!コントローラー ツーハンドルタイプ | はい       | いいえ         | 力行 1 と 4 の判定が曖昧 |
| TCPP-20001 電車で GO!コントローラー TYPE2              | はい       | はい           | 100%                     |
| TCPP-20011 電車で GO!新幹線 専用コントローラー         | はい       | はい           | 100%                     |
| TCPP-20014 電車で GO！旅情編 専用コントローラー        | はい       | はい           | 100%                     |
| マルチトレインコントローラー P4B6                      | はい       | はい           | 100%                     |
| マルチトレインコントローラー P4B7                      | はい       | はい           | 100%                     |
| マルチトレインコントローラー P5B5                      | はい       | はい           | 100%                     |
| マルチトレインコントローラー P5B7                      | はい       | はい           | 100%                     |
| マルチトレインコントローラー P5B8                      | いいえ     | はい           | 動作しないデバイスあり   |
| マルチトレインコントローラー P13B7                     | はい       | はい           | 100%                     |
| シリアル通信コントローラー                             | はい       | いいえ         | 100%                     |
| Xbox 用のコントローラー                                | はい       | いいえ         | 100%                     |
| その他 DirectInput に対応したコントローラー            | はい       | いいえ         | 100%                     |

一覧に書かれているコントローラーの一部はデフォルトでプロファイルのみを用意しているコントローラーです。その他のコントローラー（瑞起 電車でＧＯ！！専用ワンハンドルコントローラー for Nintendo Switch など）も PC に繋いでプロファイルを自作していただくことで使えるものもあります。

また、マスコンだけでなく ATS 操作用のコントローラーも使用できます。

対応コントローラーの追加要望にも対応します。[Issues](https://github.com/kusaanko/BveNumerousControllerInterface/issues)ページで報告していただけるとありがたいです。[Twitter](https://twitter.com/kusaanko)での報告でも可能です。

> [!IMPORTANT]
> ドライバーが必要と書かれたコントローラーは下のドライバーをインストールする項目を参照してください。
>
> ドライバーをインストールしなかった場合、設定画面でコントローラーが表示されません。

> [!IMPORTANT]
> 必ず使用するコントローラーには設定画面で「有効にする」にチェックを入れてください。

※「電車で GO！」は、日本およびその他の国における株式会社 タイトーの商標または登録商標です。

※その他記載されている商品名は各社の商標または登録商標です。

# 機能

- 電車で GO!コントローラー等のマスコンを BVE で使用可能にする
- BVE 起動中にコントローラが切断後、再接続された場合自動復帰します
- 各ボタンに機能が割り当てられます
- 複数のコントローラーが接続中でも動作します(ただし、同じ名前のコントローラーが複数接続中だとうまくコントローラーを選択できません)
- ATC 操作専用コントローラーが使えます
- プラグインで独自の通信規格のコントローラーを追加可能

# インストール

[Releases](https://github.com/kusaanko/BveNumerousControllerInterface/releases)ページから最新版をダウンロードします。

`Installer.zip`をダウンロードして下さい。もしインストーラーがうまくいかない場合は`NumerousControllerInterface.zip`をダウンロードし、`BveTs.exe`のあるフォルダ上に展開してください。

<img src="pic/スクリーンショット 2024-03-23 223048.png" alt="Chromeによる警告1" width="400px"></img>

<img src="pic/スクリーンショット 2024-03-23 223125.png" alt="Chromeによる警告2" width="400px"></img>

このような警告が出てきた際は`不審なファイルをダウンロード`を押してください。署名などをしていないため出る警告です。

## インストーラーによる自動インストール

NumerousControllerInterfaceInstaller.exe をダブルクリックします。セキュリティについて聞かれるので詳細情報を押して、実行してください。

<img src="pic/スクリーンショット 2024-03-23 223152.png" alt="許可1" width="400px"></img>

<img src="pic/スクリーンショット 2024-03-23 223334.png" alt="許可2" width="400px"></img>

BVE を起動し、設定画面を開き、入力デバイスを開きます。

`NumerousControllerInterface`にチェックを入れ、その他の不要な入力プラグインを無効化します。

## 手動でインストール

BVE5.8 以前なら`C:\Program Files (x86)\mackoy\BveTs5`、BVE6 以降なら`C:\Program Files\mackoy\BveTs6`を開き(もしくは BVE をインストールしたディレクトリ)、ダウンロードした zip ファイルを展開し、中身を配置します。

配置した dll ファイルを右クリックしてプロパティを開きます。(LibUsbDotNet.dll、Input Devices\Kusaanko.NumerousControllerInterface.dll)  
セキュリティを許可して下さい。

![許可](pic/1.jpg)  
BVE を起動し、設定画面を開き、入力デバイスを開きます。

NumerousControllerInterface にチェックを入れ、その他の不要な入力プラグインを無効化します。

# ドライバーをインストールする

USB 接続でコントローラーとして認識されないデバイスにはドライバーを当てる必要があります。[Zadig](https://zadig.akeo.ie/)を使用してドライバーを当ててください。ドライバーには WinUSB を使用してください。

一覧にコントローラーがないという場合は Options の List All Devices にチェックを入れてみてください。

![Zadig](pic/zadig.jpg)

## デバイス名を変える

初期状態の`Unknown Device`だとデバイスマネージャーで見にくいという方は、デバイス名の横の Edit というチェックボックスにチェックを入れるとデバイス名が編集できるようになるので、お好きな名前を入力してからドライバーをインストールしてください。

# コントローラーを有効にする

このプラグインではあらゆるコントローラーを同時に検出するため、コントローラーを有効にするという設定が必要です。

Bve の設定画面を開き、入力デバイスを開きます。

NumerousControllerInterface を選択してプロパティーをクリックして下さい。

コントローラーから使いたいコントローラーを選択して、出てきた画面の指示に従って下さい 。

コントローラーを使用するには、コントローラー v を有効にするにチェックを入れる必要があります。

# BveEX との連携機能

[こちら](https://github.com/kusaanko/BveNCIBveExPlugin)

# プラグインについて(試験的機能)

プラグイン機能を用意していますが、これは NumerousControllerInterface に統合するほどの機能でないコントローラー、完全プライベート用のコントローラーにのみ使用してください。よって、プラグインに対しては高機能な機能を提供していません。（プライベート用に対しては十分な機能ですが）このプラグインはこのプラグインのみを導入することでたくさんのコントローラーに対応できることを目的にしています。可能な限りプルリクエストお願いします！！

作成法に関しては[こちら](https://github.com/kusaanko/BveNumerousControllerInterface/blob/main/CONTRIBUTING.md)を御覧ください。

# コントリビュート、内部 API の利用方法について

[こちら](https://github.com/kusaanko/BveNumerousControllerInterface/blob/main/CONTRIBUTING.md)を御覧ください。

# 協力

サハ 209 - [@saha209](https://github.com/saha209)
そうぽん - [Twitter](https://twitter.com/So8701_10)

# ライセンス

[SlimDX](https://github.com/SlimDX/slimdx) - Copyright (c) 2007-2012 SlimDX Group [MIT License](https://github.com/SlimDX/slimdx/blob/master/License.txt)

[MIT License](https://github.com/JamesNK/Newtonsoft.Json/blob/master/LICENSE.md)

[LibUsbDotNet](https://github.com/LibUsbDotNet/LibUsbDotNet) - [GNU Lesser General Public License v3.0](https://github.com/LibUsbDotNet/LibUsbDotNet/blob/master/LICENSE)
# アナログブレーキハンドルの設定

アナログブレーキを持つコントローラーでは、設定画面の「ブレーキハンドル」タブから操作方式を設定できます。既存の設定は従来どおりの動作です。

- **従来の角度指定**: 入力範囲を車両のノッチ数に合わせて直接分割します。
- **角度プロファイル**: コントローラーの入力角度をノッチごとの開始角度と直接比較します。80°と90°の均等割り当てを用意しており、独自の境界角度も作成できます。
- **加圧・保持・減圧**: 保持位置を境に、加圧・減圧している時間に応じて制動指令を変化させます。車両開始時と非常ブレーキ使用後は常用最大の指令から始まり、減圧操作で緩めます。

「保持不感帯」は保持位置から片側への幅です。旅情コントローラーの新規設定では保持位置が97.5°、保持不感帯が30°となり、67.5°～127.5°の範囲で保ちます。実機ごとに異なるため、設定画面でハンドルを「保ち」の中央に合わせ、保持位置の「現在値を取得」を押して調整してください。「保ち下限を取得」「保ち上限を取得」でも範囲を設定できます。保存済みの設定は同じ位置に対応する角度として表示されます。

「現在値」ボタンでコントローラーを動かした位置を校正値として記録できます。旅情コントローラーの入力は減圧側30°から常用最大側180°へ換算します。ノッチに割り当てる角度はこの入力角度と直接比較します。入力角度は実測された回転角ではありません。非常はコントローラー側の非常位置で判定します。

車両開始時の確認を有効にすると、操作方式とプロファイルを選択できます。角度プロファイルは、車両の段数に合わせた均等割り当てか、ノッチごとの開始角度の指定を選べます。個別指定では各行に角度を入力するか、ハンドルを目的の位置に動かして「現在位置を設定」を押してください。現在角度は校正値と常用最大角度から換算します。個別指定の段数と車両の常用段数が一致しない場合は、開始時に別の設定を選択する必要があります。
