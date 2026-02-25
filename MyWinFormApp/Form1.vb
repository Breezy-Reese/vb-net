Public Class Form1
    ' Question 1: Rectangle Area and Perimeter Calculator
    Private Sub btnCalculateRectangle_Click(sender As Object, e As EventArgs) Handles btnCalculateRectangle.Click
        Try
            ' Accept length and breadth from textboxes
            Dim length As Double = CDbl(txtLength.Text)
            Dim breadth As Double = CDbl(txtBreadth.Text)
            
            ' Compute area and perimeter
            Dim area As Double = length * breadth
            Dim perimeter As Double = 2 * (length + breadth)
            
            ' Output results
            txtRectangleArea.Text = area.ToString("0.00")
            txtRectanglePerimeter.Text = perimeter.ToString("0.00")
            
        Catch ex As Exception
            MessageBox.Show("Please enter valid numbers for length and breadth", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    ' Question 2: Scores Calculator
    Private Sub btnCalculateScores_Click(sender As Object, e As EventArgs) Handles btnCalculateScores.Click
        Try
            ' Accept three scores from textboxes
            Dim digitalLit As Double = CDbl(txtDigitalLit.Text)
            Dim clientSide As Double = CDbl(txtClientSide.Text)
            Dim serverSide As Double = CDbl(txtServerSide.Text)
            
            ' Compute total and average
            Dim totalScore As Double = digitalLit + clientSide + serverSide
            Dim averageScore As Double = totalScore / 3
            
            ' Output results to textboxes
            txtTotalScore.Text = totalScore.ToString("0.00")
            txtAverageScore.Text = averageScore.ToString("0.00")
            
        Catch ex As Exception
            MessageBox.Show("Please enter valid numbers for all scores", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    ' Clear all fields
    Private Sub btnClearAll_Click(sender As Object, e As EventArgs) Handles btnClearAll.Click
        ' Clear rectangle fields
        txtLength.Clear()
        txtBreadth.Clear()
        txtRectangleArea.Clear()
        txtRectanglePerimeter.Clear()
        
        ' Clear scores fields
        txtDigitalLit.Clear()
        txtClientSide.Clear()
        txtServerSide.Clear()
        txtTotalScore.Clear()
        txtAverageScore.Clear()
    End Sub
    
    ' Exit application
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub
End Class