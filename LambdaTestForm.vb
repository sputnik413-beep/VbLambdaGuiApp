Imports Amazon
Imports Amazon.Lambda
Imports Amazon.Lambda.Model
Imports System.IO
Imports System.Windows.Forms
Imports System.Drawing

' クラス名もファイル名に合わせます
Public Class LambdaTestForm
    Inherits Form

    Private WithEvents btnExecute As Button
    Private lblStatus As Label

    Public Sub New()
        ' 画面のデザイン設定
        Me.Text = "AWS Lambda 実行ツール"
        Me.Size = New Size(350, 200)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedSingle

        lblStatus = New Label() With {
            .Text = "ボタンを押すとDB操作を開始します",
            .Location = New Point(20, 30),
            .Size = New Size(300, 20),
            .TextAlign = ContentAlignment.MiddleCenter
        }

        btnExecute = New Button() With {
            .Text = "Lambdaを実行",
            .Location = New Point(110, 80),
            .Size = New Size(120, 40),
            .BackColor = Color.LightBlue
        }
        
        Me.Controls.Add(lblStatus)
        Me.Controls.Add(btnExecute)
    End Sub

    ' 非同期でLambdaを呼び出す
    Private Async Sub btnExecute_Click(sender As Object, e As EventArgs) Handles btnExecute.Click
        btnExecute.Enabled = False
        lblStatus.Text = "実行中..."
        
        Dim region As RegionEndpoint = RegionEndpoint.APNortheast1
        
        Using client As New AmazonLambdaClient(region)
            ' 前回のLambda関数名を指定
            Dim request As New InvokeRequest() With {
                .FunctionName = "api-handler-aurora-postgresql",
                .Payload = "{ ""name"": ""VB_GUI_Local_User"" }"
            }

            Try
                ' 非同期実行（Await）で画面が固まらないようにします
                Dim response = Await client.InvokeAsync(request)
                
                Using reader As New StreamReader(response.Payload)
                    Dim result = reader.ReadToEnd()
                    ' メッセージボックスで結果を表示
                    MessageBox.Show(result, "実行成功", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Using
                lblStatus.Text = "前回の実行：成功"

            Catch ex As Exception
                MessageBox.Show("エラーが発生しました：" & vbCrLf & ex.Message, 
                "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
                lblStatus.Text = "前回の実行：失敗"
            Finally
                btnExecute.Enabled = True
            End Try
        End Using
    End Sub

    <STAThread>
    Shared Sub Main()
        Application.EnableVisualStyles()
        ' 起動するフォームを指定
        Application.Run(New LambdaTestForm())
    End Sub
End Class