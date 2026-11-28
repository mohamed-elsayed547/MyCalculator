
Imports System
Imports System.Windows.Forms
Imports System.Drawing
Imports System.Data

Module Program

    <STAThread>
    Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New CalculatorForm())
    End Sub

End Module

Public Class CalculatorForm
    Inherits Form

    Private display As New TextBox()

    Public Sub New()
        Me.Text = "My Calculator"
        Me.Size = New Size(350, 450)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(32, 35, 42)

        display.Font = New Font("Arial", 24)
        display.Location = New Point(15, 20)
        display.Size = New Size(305, 55)
        display.TextAlign = HorizontalAlignment.Right
        Me.Controls.Add(display)

        Dim values As String(,) = {
            {"7", "8", "9", "/"},
            {"4", "5", "6", "*"},
            {"1", "2", "3", "-"},
            {"0", ".", "C", "+"}
        }

        For r As Integer = 0 To 3
            For c As Integer = 0 To 3
                Dim b As New Button()
                b.Text = values(r, c)
                b.Font = New Font("Arial", 18)
                b.Size = New Size(70, 60)
                b.Location = New Point(15 + c * 78, 100 + r * 65)
                b.BackColor = Color.FromArgb(89, 98, 115)
                b.ForeColor = Color.White
                AddHandler b.Click, AddressOf ButtonClick
                Me.Controls.Add(b)
            Next
        Next

        Dim equal As New Button()
        equal.Text = "="
        equal.Font = New Font("Arial", 22)
        equal.Location = New Point(15, 370)
        equal.Size = New Size(305, 40)
        equal.BackColor = Color.DodgerBlue
        equal.ForeColor = Color.White
        AddHandler equal.Click, AddressOf Calculate
        Me.Controls.Add(equal)
    End Sub

    Private Sub ButtonClick(sender As Object, e As EventArgs)
        Dim b As Button = CType(sender, Button)

        If b.Text = "C" Then
            display.Clear()
        Else
            display.Text &= b.Text
        End If
    End Sub

    Private Sub Calculate(sender As Object, e As EventArgs)
        Try
            Dim result = New DataTable().Compute(display.Text, Nothing)
            display.Text = Convert.ToString(result)
        Catch
            display.Text = "Error"
        End Try
    End Sub

End Class
