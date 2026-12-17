# XamNumericEditor: フォーカスが設定された際にGotFocusイベントを、フォーカスが外れた際にLostFocusイベントをハンドルする

XamNumericEditor のフォーカスの取得と喪失を、`GotFocus` と `LostFocus` で検知するサンプルです。
`XamNumericEditor` は内部のエディターにフォーカスが当たるため、`e.OriginalSource` の型を調べて内部エディターが対象のときだけ処理します。`LostFocus` では Escape キーの押下も考慮しています。

詳しい解説は、KB 記事「[XamNumericEditor: フォーカスが設定された際にGotFocusイベントを、フォーカスが外れた際にLostFocusイベントをハンドルする](https://kb.jp.infragistics.com/?p=6369)」を参照してください。

## ポイント

- [MainWindow.xaml.cs](KB6369-SampleApp1/MainWindow.xaml.cs): `xamNumericEditor1_GotFocus` と `xamNumericEditor1_LostFocus` で、`e.OriginalSource` の型と Escape キーの状態を判定し、出力ウィンドウにログを書いています。
- [MainWindow.xaml](KB6369-SampleApp1/MainWindow.xaml): `XamNumericEditor` に両イベントを設定し、フォーカスを外す操作用の `TextBox` を置いています。

## 実行方法

Visual Studio でソリューション `KB6369-SampleApp1.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework v4.8 で、Infragistics WPF 20.2 のアセンブリを参照します。これらのアセンブリは NuGet ではなく、Infragistics 製品のインストールによる参照です。作成時点の版のまま保存してあります。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
