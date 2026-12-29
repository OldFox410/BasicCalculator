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
