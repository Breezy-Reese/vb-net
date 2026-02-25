<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        ' Labels for Rectangle Section
        Me.lblRectangleTitle = New System.Windows.Forms.Label()
        Me.lblLength = New System.Windows.Forms.Label()
        Me.lblBreadth = New System.Windows.Forms.Label()
        Me.lblArea = New System.Windows.Forms.Label()
        Me.lblPerimeter = New System.Windows.Forms.Label()
        
        ' TextBoxes for Rectangle Section
        Me.txtLength = New System.Windows.Forms.TextBox()
        Me.txtBreadth = New System.Windows.Forms.TextBox()
        Me.txtRectangleArea = New System.Windows.Forms.TextBox()
        Me.txtRectanglePerimeter = New System.Windows.Forms.TextBox()
        
        ' Button for Rectangle Calculation
        Me.btnCalculateRectangle = New System.Windows.Forms.Button()
        
        ' Labels for Scores Section
        Me.lblScoresTitle = New System.Windows.Forms.Label()
        Me.lblDigitalLit = New System.Windows.Forms.Label()
        Me.lblClientSide = New System.Windows.Forms.Label()
        Me.lblServerSide = New System.Windows.Forms.Label()
        Me.lblTotalScore = New System.Windows.Forms.Label()
        Me.lblAverageScore = New System.Windows.Forms.Label()
        
        ' TextBoxes for Scores Section
        Me.txtDigitalLit = New System.Windows.Forms.TextBox()
        Me.txtClientSide = New System.Windows.Forms.TextBox()
        Me.txtServerSide = New System.Windows.Forms.TextBox()
        Me.txtTotalScore = New System.Windows.Forms.TextBox()
        Me.txtAverageScore = New System.Windows.Forms.TextBox()
        
        ' Button for Scores Calculation
        Me.btnCalculateScores = New System.Windows.Forms.Button()
        
        ' Control Buttons
        Me.btnClearAll = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        
        ' Form1
        Me.SuspendLayout()
        
        ' 
        ' lblRectangleTitle
        ' 
        Me.lblRectangleTitle.AutoSize = True
        Me.lblRectangleTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRectangleTitle.Location = New System.Drawing.Point(30, 20)
        Me.lblRectangleTitle.Name = "lblRectangleTitle"
        Me.lblRectangleTitle.Size = New System.Drawing.Size(320, 20)
        Me.lblRectangleTitle.TabIndex = 0
        Me.lblRectangleTitle.Text = "RECTANGLE AREA AND PERIMETER"
        
        ' 
        ' lblLength
        ' 
        Me.lblLength.AutoSize = True
        Me.lblLength.Location = New System.Drawing.Point(30, 60)
        Me.lblLength.Name = "lblLength"
        Me.lblLength.Size = New System.Drawing.Size(43, 13)
        Me.lblLength.TabIndex = 1
        Me.lblLength.Text = "Length:"
        
        ' 
        ' txtLength
        ' 
        Me.txtLength.Location = New System.Drawing.Point(120, 57)
        Me.txtLength.Name = "txtLength"
        Me.txtLength.Size = New System.Drawing.Size(150, 20)
        Me.txtLength.TabIndex = 2
        
        ' 
        ' lblBreadth
        ' 
        Me.lblBreadth.AutoSize = True
        Me.lblBreadth.Location = New System.Drawing.Point(30, 90)
        Me.lblBreadth.Name = "lblBreadth"
        Me.lblBreadth.Size = New System.Drawing.Size(49, 13)
        Me.lblBreadth.TabIndex = 3
        Me.lblBreadth.Text = "Breadth:"
        
        ' 
        ' txtBreadth
        ' 
        Me.txtBreadth.Location = New System.Drawing.Point(120, 87)
        Me.txtBreadth.Name = "txtBreadth"
        Me.txtBreadth.Size = New System.Drawing.Size(150, 20)
        Me.txtBreadth.TabIndex = 4
        
        ' 
        ' btnCalculateRectangle
        ' 
        Me.btnCalculateRectangle.Location = New System.Drawing.Point(30, 120)
        Me.btnCalculateRectangle.Name = "btnCalculateRectangle"
        Me.btnCalculateRectangle.Size = New System.Drawing.Size(150, 30)
        Me.btnCalculateRectangle.TabIndex = 5
        Me.btnCalculateRectangle.Text = "Calculate Rectangle"
        Me.btnCalculateRectangle.UseVisualStyleBackColor = True
        
        ' 
        ' lblArea
        ' 
        Me.lblArea.AutoSize = True
        Me.lblArea.Location = New System.Drawing.Point(30, 160)
        Me.lblArea.Name = "lblArea"
        Me.lblArea.Size = New System.Drawing.Size(32, 13)
        Me.lblArea.TabIndex = 6
        Me.lblArea.Text = "Area:"
        
        ' 
        ' txtRectangleArea
        ' 
        Me.txtRectangleArea.Location = New System.Drawing.Point(120, 157)
        Me.txtRectangleArea.Name = "txtRectangleArea"
        Me.txtRectangleArea.ReadOnly = True
        Me.txtRectangleArea.Size = New System.Drawing.Size(150, 20)
        Me.txtRectangleArea.TabIndex = 7
        
        ' 
        ' lblPerimeter
        ' 
        Me.lblPerimeter.AutoSize = True
        Me.lblPerimeter.Location = New System.Drawing.Point(30, 190)
        Me.lblPerimeter.Name = "lblPerimeter"
        Me.lblPerimeter.Size = New System.Drawing.Size(54, 13)
        Me.lblPerimeter.TabIndex = 8
        Me.lblPerimeter.Text = "Perimeter:"
        
        ' 
        ' txtRectanglePerimeter
        ' 
        Me.txtRectanglePerimeter.Location = New System.Drawing.Point(120, 187)
        Me.txtRectanglePerimeter.Name = "txtRectanglePerimeter"
        Me.txtRectanglePerimeter.ReadOnly = True
        Me.txtRectanglePerimeter.Size = New System.Drawing.Size(150, 20)
        Me.txtRectanglePerimeter.TabIndex = 9
        
        ' 
        ' lblScoresTitle
        ' 
        Me.lblScoresTitle.AutoSize = True
        Me.lblScoresTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblScoresTitle.Location = New System.Drawing.Point(30, 230)
        Me.lblScoresTitle.Name = "lblScoresTitle"
        Me.lblScoresTitle.Size = New System.Drawing.Size(215, 20)
        Me.lblScoresTitle.TabIndex = 10
        Me.lblScoresTitle.Text = "STUDENT SCORES CALCULATOR"
        
        ' 
        ' lblDigitalLit
        ' 
        Me.lblDigitalLit.AutoSize = True
        Me.lblDigitalLit.Location = New System.Drawing.Point(30, 270)
        Me.lblDigitalLit.Name = "lblDigitalLit"
        Me.lblDigitalLit.Size = New System.Drawing.Size(81, 13)
        Me.lblDigitalLit.TabIndex = 11
        Me.lblDigitalLit.Text = "Digital Literacy:"
        
        ' 
        ' txtDigitalLit
        ' 
        Me.txtDigitalLit.Location = New System.Drawing.Point(150, 267)
        Me.txtDigitalLit.Name = "txtDigitalLit"
        Me.txtDigitalLit.Size = New System.Drawing.Size(150, 20)
        Me.txtDigitalLit.TabIndex = 12
        
        ' 
        ' lblClientSide
        ' 
        Me.lblClientSide.AutoSize = True
        Me.lblClientSide.Location = New System.Drawing.Point(30, 300)
        Me.lblClientSide.Name = "lblClientSide"
        Me.lblClientSide.Size = New System.Drawing.Size(62, 13)
        Me.lblClientSide.TabIndex = 13
        Me.lblClientSide.Text = "Client-Side:"
        
        ' 
        ' txtClientSide
        ' 
        Me.txtClientSide.Location = New System.Drawing.Point(150, 297)
        Me.txtClientSide.Name = "txtClientSide"
        Me.txtClientSide.Size = New System.Drawing.Size(150, 20)
        Me.txtClientSide.TabIndex = 14
        
        ' 
        ' lblServerSide
        ' 
        Me.lblServerSide.AutoSize = True
        Me.lblServerSide.Location = New System.Drawing.Point(30, 330)
        Me.lblServerSide.Name = "lblServerSide"
        Me.lblServerSide.Size = New System.Drawing.Size(66, 13)
        Me.lblServerSide.TabIndex = 15
        Me.lblServerSide.Text = "Server-Side:"
        
        ' 
        ' txtServerSide
        ' 
        Me.txtServerSide.Location = New System.Drawing.Point(150, 327)
        Me.txtServerSide.Name = "txtServerSide"
        Me.txtServerSide.Size = New System.Drawing.Size(150, 20)
        Me.txtServerSide.TabIndex = 16
        
        ' 
        ' btnCalculateScores
        ' 
        Me.btnCalculateScores.Location = New System.Drawing.Point(30, 360)
        Me.btnCalculateScores.Name = "btnCalculateScores"
        Me.btnCalculateScores.Size = New System.Drawing.Size(150, 30)
        Me.btnCalculateScores.TabIndex = 17
        Me.btnCalculateScores.Text = "Calculate Scores"
        Me.btnCalculateScores.UseVisualStyleBackColor = True
        
        ' 
        ' lblTotalScore
        ' 
        Me.lblTotalScore.AutoSize = True
        Me.lblTotalScore.Location = New System.Drawing.Point(30, 400)
        Me.lblTotalScore.Name = "lblTotalScore"
        Me.lblTotalScore.Size = New System.Drawing.Size(67, 13)
        Me.lblTotalScore.TabIndex = 18
        Me.lblTotalScore.Text = "Total Score:"
        
        ' 
        ' txtTotalScore
        ' 
        Me.txtTotalScore.Location = New System.Drawing.Point(150, 397)
        Me.txtTotalScore.Name = "txtTotalScore"
        Me.txtTotalScore.ReadOnly = True
        Me.txtTotalScore.Size = New System.Drawing.Size(150, 20)
        Me.txtTotalScore.TabIndex = 19
        
        ' 
        ' lblAverageScore
        ' 
        Me.lblAverageScore.AutoSize = True
        Me.lblAverageScore.Location = New System.Drawing.Point(30, 430)
        Me.lblAverageScore.Name = "lblAverageScore"
        Me.lblAverageScore.Size = New System.Drawing.Size(81, 13)
        Me.lblAverageScore.TabIndex = 20
        Me.lblAverageScore.Text = "Average Score:"
        
        ' 
        ' txtAverageScore
        ' 
        Me.txtAverageScore.Location = New System.Drawing.Point(150, 427)
        Me.txtAverageScore.Name = "txtAverageScore"
        Me.txtAverageScore.ReadOnly = True
        Me.txtAverageScore.Size = New System.Drawing.Size(150, 20)
        Me.txtAverageScore.TabIndex = 21
        
        ' 
        ' btnClearAll
        ' 
        Me.btnClearAll.Location = New System.Drawing.Point(30, 470)
        Me.btnClearAll.Name = "btnClearAll"
        Me.btnClearAll.Size = New System.Drawing.Size(100, 30)
        Me.btnClearAll.TabIndex = 22
        Me.btnClearAll.Text = "Clear All"
        Me.btnClearAll.UseVisualStyleBackColor = True
        
        ' 
        ' btnExit
        ' 
        Me.btnExit.Location = New System.Drawing.Point(150, 470)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(100, 30)
        Me.btnExit.TabIndex = 23
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        
        ' 
        ' Form1
        ' 
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(400, 520)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnClearAll)
        Me.Controls.Add(Me.txtAverageScore)
        Me.Controls.Add(Me.lblAverageScore)
        Me.Controls.Add(Me.txtTotalScore)
        Me.Controls.Add(Me.lblTotalScore)
        Me.Controls.Add(Me.btnCalculateScores)
        Me.Controls.Add(Me.txtServerSide)
        Me.Controls.Add(Me.lblServerSide)
        Me.Controls.Add(Me.txtClientSide)
        Me.Controls.Add(Me.lblClientSide)
        Me.Controls.Add(Me.txtDigitalLit)
        Me.Controls.Add(Me.lblDigitalLit)
        Me.Controls.Add(Me.lblScoresTitle)
        Me.Controls.Add(Me.txtRectanglePerimeter)
        Me.Controls.Add(Me.lblPerimeter)
        Me.Controls.Add(Me.txtRectangleArea)
        Me.Controls.Add(Me.lblArea)
        Me.Controls.Add(Me.btnCalculateRectangle)
        Me.Controls.Add(Me.txtBreadth)
        Me.Controls.Add(Me.lblBreadth)
        Me.Controls.Add(Me.txtLength)
        Me.Controls.Add(Me.lblLength)
        Me.Controls.Add(Me.lblRectangleTitle)
        Me.Name = "Form1"
        Me.Text = "EDP Practical One - Combined Program"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    ' Control declarations
    Friend WithEvents lblRectangleTitle As Label
    Friend WithEvents lblLength As Label
    Friend WithEvents txtLength As TextBox
    Friend WithEvents lblBreadth As Label
    Friend WithEvents txtBreadth As TextBox
    Friend WithEvents btnCalculateRectangle As Button
    Friend WithEvents lblArea As Label
    Friend WithEvents txtRectangleArea As TextBox
    Friend WithEvents lblPerimeter As Label
    Friend WithEvents txtRectanglePerimeter As TextBox
    Friend WithEvents lblScoresTitle As Label
    Friend WithEvents lblDigitalLit As Label
    Friend WithEvents txtDigitalLit As TextBox
    Friend WithEvents lblClientSide As Label
    Friend WithEvents txtClientSide As TextBox
    Friend WithEvents lblServerSide As Label
    Friend WithEvents txtServerSide As TextBox
    Friend WithEvents btnCalculateScores As Button
    Friend WithEvents lblTotalScore As Label
    Friend WithEvents txtTotalScore As TextBox
    Friend WithEvents lblAverageScore As Label
    Friend WithEvents txtAverageScore As TextBox
    Friend WithEvents btnClearAll As Button
    Friend WithEvents btnExit As Button

End Class