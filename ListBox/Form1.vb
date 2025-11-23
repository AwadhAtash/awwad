Public Class Form1

    Public Size As Integer = Integer.Parse(InputBox("Please Enter Lenfth Array ", "Length Array"))
    Public Arr(Size), i As Integer

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ProgressBar1.Minimum = 0
        ProgressBar1.Maximum = UBound(Arr) - 1
    End Sub




    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Array.Sort(Arr)

        For i = 1 To Size
            ListBox2.Items.Add(Arr(i))
        Next
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        Array.Reverse(Arr)

        For i = 0 To Size - 1
            ListBox3.Items.Add(Arr(i))
        Next

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        TextBox1.Text = UBound(Arr)
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        TextBox2.Text = LBound(Arr)
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Dim Max As Integer
        Max = Arr(0)
        For i = 1 To Size
            If Max < Arr(i) Then
                Max = Arr(i)
            End If
        Next

        TextBox6.Text = Max

    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Dim Min As Integer
        Min = Arr(0)
        For i = 1 To Size - 1
            If Min > Arr(i) Then
                Min = Arr(i)
            End If
        Next

        TextBox5.Text = Min

    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Dim Sum As Integer = 0
        Dim Average As Integer = 0

        For i = 0 To Size
            Sum += Arr(i)
        Next

        Average = Sum / Size


        TextBox4.Text = Average

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim Sum As Integer = 0

        For i = 0 To Size
            Sum += Arr(i)
        Next

        TextBox3.Text = Sum
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Me.Close()
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        Me.Hide()
        Form2.Show()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        For i = 0 To Size - 1

            Arr(i) = InputBox("Enter The Result " & i + 1)

            ListBox1.Items.Add(Arr(i))

            ProgressBar1.Value = i

            Label5.Text = "%" & i + 1

        Next

    End Sub

End Class
