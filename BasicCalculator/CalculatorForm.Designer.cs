using System.Globalization;

namespace BasicCalculator;

partial class CalculatorForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        buttonAddition = new Button();
        buttonNine = new Button();
        buttonEight = new Button();
        buttonSeven = new Button();
        buttonSubtraction = new Button();
        buttonSix = new Button();
        buttonFive = new Button();
        buttonFour = new Button();
        buttonDivision = new Button();
        buttonThree = new Button();
        buttonTwo = new Button();
        buttonOne = new Button();
        buttonMultiplication = new Button();
        buttonDot = new Button();
        buttonCalculation = new Button();
        buttonZero = new Button();
        buttonClear = new Button();
        buttonOpenBrecket = new Button();
        buttonCloseBracket = new Button();
        buttonRemove = new Button();
        resultTextBox = new TextBox();
        expresstionTextBox = new TextBox();
        SuspendLayout();
        // 
        // buttonAddition
        // 
        buttonAddition.Location = new Point(172, 124);
        buttonAddition.Name = "buttonAddition";
        buttonAddition.Size = new Size(48, 48);
        buttonAddition.TabIndex = 7;
        buttonAddition.Text = "+";
        buttonAddition.UseVisualStyleBackColor = true;
        // 
        // buttonNine
        // 
        buttonNine.Location = new Point(118, 124);
        buttonNine.Name = "buttonNine";
        buttonNine.Size = new Size(48, 48);
        buttonNine.TabIndex = 6;
        buttonNine.Text = "9";
        buttonNine.UseVisualStyleBackColor = true;
        // 
        // buttonEight
        // 
        buttonEight.Location = new Point(64, 124);
        buttonEight.Name = "buttonEight";
        buttonEight.Size = new Size(48, 48);
        buttonEight.TabIndex = 5;
        buttonEight.Text = "8";
        buttonEight.UseVisualStyleBackColor = true;
        // 
        // buttonSeven
        // 
        buttonSeven.Location = new Point(10, 124);
        buttonSeven.Name = "buttonSeven";
        buttonSeven.Size = new Size(48, 48);
        buttonSeven.TabIndex = 4;
        buttonSeven.Text = "7";
        buttonSeven.UseVisualStyleBackColor = true;
        // 
        // buttonSubtraction
        // 
        buttonSubtraction.Location = new Point(172, 178);
        buttonSubtraction.Name = "buttonSubtraction";
        buttonSubtraction.Size = new Size(48, 48);
        buttonSubtraction.TabIndex = 11;
        buttonSubtraction.Text = "-";
        buttonSubtraction.UseVisualStyleBackColor = true;
        // 
        // buttonSix
        // 
        buttonSix.Location = new Point(118, 178);
        buttonSix.Name = "buttonSix";
        buttonSix.Size = new Size(48, 48);
        buttonSix.TabIndex = 10;
        buttonSix.Text = "6";
        buttonSix.UseVisualStyleBackColor = true;
        // 
        // buttonFive
        // 
        buttonFive.Location = new Point(64, 178);
        buttonFive.Name = "buttonFive";
        buttonFive.Size = new Size(48, 48);
        buttonFive.TabIndex = 9;
        buttonFive.Text = "5";
        buttonFive.UseVisualStyleBackColor = true;
        // 
        // buttonFour
        // 
        buttonFour.Location = new Point(10, 178);
        buttonFour.Name = "buttonFour";
        buttonFour.Size = new Size(48, 48);
        buttonFour.TabIndex = 8;
        buttonFour.Text = "4";
        buttonFour.UseVisualStyleBackColor = true;
        // 
        // buttonDivision
        // 
        buttonDivision.Location = new Point(172, 232);
        buttonDivision.Name = "buttonDivision";
        buttonDivision.Size = new Size(48, 48);
        buttonDivision.TabIndex = 15;
        buttonDivision.Text = "/";
        buttonDivision.UseVisualStyleBackColor = true;
        // 
        // buttonThree
        // 
        buttonThree.Location = new Point(118, 232);
        buttonThree.Name = "buttonThree";
        buttonThree.Size = new Size(48, 48);
        buttonThree.TabIndex = 14;
        buttonThree.Text = "3";
        buttonThree.UseVisualStyleBackColor = true;
        // 
        // buttonTwo
        // 
        buttonTwo.Location = new Point(64, 232);
        buttonTwo.Name = "buttonTwo";
        buttonTwo.Size = new Size(48, 48);
        buttonTwo.TabIndex = 13;
        buttonTwo.Text = "2";
        buttonTwo.UseVisualStyleBackColor = true;
        // 
        // buttonOne
        // 
        buttonOne.Location = new Point(10, 232);
        buttonOne.Name = "buttonOne";
        buttonOne.Size = new Size(48, 48);
        buttonOne.TabIndex = 12;
        buttonOne.Text = "1";
        buttonOne.UseVisualStyleBackColor = true;
        // 
        // buttonMultiplication
        // 
        buttonMultiplication.Location = new Point(172, 286);
        buttonMultiplication.Name = "buttonMultiplication";
        buttonMultiplication.Size = new Size(48, 48);
        buttonMultiplication.TabIndex = 19;
        buttonMultiplication.Text = "*";
        buttonMultiplication.UseVisualStyleBackColor = true;
        // 
        // buttonDot
        // 
        buttonDot.Location = new Point(64, 286);
        buttonDot.Name = "buttonDot";
        buttonDot.Size = new Size(48, 48);
        buttonDot.TabIndex = 18;
        buttonDot.Text = ".";
        buttonDot.UseVisualStyleBackColor = true;
        // 
        // buttonCalculation
        // 
        buttonCalculation.Location = new Point(118, 286);
        buttonCalculation.Name = "buttonCalculation";
        buttonCalculation.Size = new Size(48, 48);
        buttonCalculation.TabIndex = 17;
        buttonCalculation.Text = "=";
        buttonCalculation.UseVisualStyleBackColor = true;
        // 
        // buttonZero
        // 
        buttonZero.Location = new Point(10, 286);
        buttonZero.Name = "buttonZero";
        buttonZero.Size = new Size(48, 48);
        buttonZero.TabIndex = 16;
        buttonZero.Text = "0";
        buttonZero.UseVisualStyleBackColor = true;
        // 
        // buttonClear
        // 
        buttonClear.Location = new Point(10, 70);
        buttonClear.Name = "buttonClear";
        buttonClear.Size = new Size(48, 48);
        buttonClear.TabIndex = 20;
        buttonClear.Text = "C";
        buttonClear.UseVisualStyleBackColor = true;
        // 
        // buttonOpenBrecket
        // 
        buttonOpenBrecket.Location = new Point(64, 70);
        buttonOpenBrecket.Name = "buttonOpenBrecket";
        buttonOpenBrecket.Size = new Size(48, 48);
        buttonOpenBrecket.TabIndex = 21;
        buttonOpenBrecket.Text = "(";
        buttonOpenBrecket.UseVisualStyleBackColor = true;
        // 
        // buttonCloseBracket
        // 
        buttonCloseBracket.Location = new Point(118, 70);
        buttonCloseBracket.Name = "buttonCloseBracket";
        buttonCloseBracket.Size = new Size(48, 48);
        buttonCloseBracket.TabIndex = 22;
        buttonCloseBracket.Text = ")";
        buttonCloseBracket.UseVisualStyleBackColor = true;
        // 
        // buttonRemove
        // 
        buttonRemove.Location = new Point(172, 70);
        buttonRemove.Name = "buttonRemove";
        buttonRemove.Size = new Size(48, 48);
        buttonRemove.TabIndex = 23;
        buttonRemove.Text = "⌫";
        buttonRemove.UseVisualStyleBackColor = true;
        // 
        // resultTextBox
        // 
        resultTextBox.Location = new Point(12, 41);
        resultTextBox.Name = "resultTextBox";
        resultTextBox.Size = new Size(208, 23);
        resultTextBox.TabIndex = 24;
        resultTextBox.ReadOnly = true;
        resultTextBox.TextAlign = HorizontalAlignment.Right;
        // 
        // expresstionTextBox
        // 
        expresstionTextBox.Location = new Point(12, 12);
        expresstionTextBox.Name = "expresstionTextBox";
        expresstionTextBox.Size = new Size(208, 23);
        expresstionTextBox.TabIndex = 25;
        expresstionTextBox.ReadOnly = true;
        expresstionTextBox.TextAlign = HorizontalAlignment.Right;
        // 
        // CalculatorForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        KeyPreview = true;
        ClientSize = new Size(232, 346);
        Controls.Add(expresstionTextBox);
        Controls.Add(resultTextBox);
        Controls.Add(buttonClear);
        Controls.Add(buttonOpenBrecket);
        Controls.Add(buttonCloseBracket);
        Controls.Add(buttonRemove);
        Controls.Add(buttonMultiplication);
        Controls.Add(buttonDot);
        Controls.Add(buttonCalculation);
        Controls.Add(buttonZero);
        Controls.Add(buttonDivision);
        Controls.Add(buttonOne);
        Controls.Add(buttonTwo);
        Controls.Add(buttonThree);
        Controls.Add(buttonFour);
        Controls.Add(buttonFive);
        Controls.Add(buttonSix);
        Controls.Add(buttonSeven);
        Controls.Add(buttonEight);
        Controls.Add(buttonNine);
        Controls.Add(buttonSubtraction);
        Controls.Add(buttonAddition);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Name = "CalculatorForm";
        Text = "CalculatorForm";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button buttonZero;
    private Button buttonOne;
    private Button buttonTwo;
    private Button buttonThree;
    private Button buttonFour;
    private Button buttonFive;
    private Button buttonSix;
    private Button buttonSeven;
    private Button buttonEight;
    private Button buttonNine;
    private Button buttonAddition;
    private Button buttonSubtraction;
    private Button buttonDivision;
    private Button buttonMultiplication;
    private Button buttonDot;
    private Button buttonCalculation;
    private Button buttonClear;
    private Button buttonOpenBrecket;
    private Button buttonCloseBracket;
    private Button buttonRemove;
    private TextBox resultTextBox;
    private TextBox expresstionTextBox;
}
