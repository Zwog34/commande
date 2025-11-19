Public Class Form1
    Dim prix As Double
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lstboison.Items.Add("café")
        lstboison.Items.Add("jus d'orange")
        lstboison.Items.Add("eau minérale")
        lstboison.Items.Add("citronade")
    End Sub

    Private Sub btn_commander_click_Click(sender As Object, e As EventArgs) Handles btn_commander_click.Click
        Dim commande As String
        If rdpizza.Checked Then
            commande = "Pizza"
            prix = 20
        ElseIf rdburger.Checked Then
            commande = "Burger"
            prix = 8
        Else
            commande = "pates"
            prix = 3
        End If
        For Each ctrl In GrSuppElements.Controls
            If ctrl.Checked Then
                commande = commande + " " + ctrl.Text
                If ctrl.Text = "Fromage" Then
                    prix = prix + 2
                ElseIf ctrl.Text = "Frites" Then
                    prix = prix + 2
                ElseIf ctrl.Text = "Dessert" Then
                    prix = prix + 4
                End If
            End If
        Next
        commande = commande & " " & lstboison.SelectedItem
            prix = prix + 10

            lblAfficher.Text = commande & " total : " & prix
    End Sub
End Class




