using System;

namespace Bookstore
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.textTitle2 = new System.Windows.Forms.TextBox();
            this.comboBoxAuthor2 = new System.Windows.Forms.ComboBox();
            this.comboBoxGenre2 = new System.Windows.Forms.ComboBox();
            this.radioButtonYes2 = new System.Windows.Forms.RadioButton();
            this.radioButtonNo2 = new System.Windows.Forms.RadioButton();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textTitle2
            // 
            this.textTitle2.Location = new System.Drawing.Point(446, 12);
            this.textTitle2.Name = "textTitle2";
            this.textTitle2.Size = new System.Drawing.Size(314, 22);
            this.textTitle2.TabIndex = 0;
            this.textTitle2.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // comboBoxAuthor2
            // 
            this.comboBoxAuthor2.FormattingEnabled = true;
            this.comboBoxAuthor2.Location = new System.Drawing.Point(446, 67);
            this.comboBoxAuthor2.Name = "comboBoxAuthor2";
            this.comboBoxAuthor2.Size = new System.Drawing.Size(319, 24);
            this.comboBoxAuthor2.TabIndex = 1;
            // 
            // comboBoxGenre2
            // 
            this.comboBoxGenre2.FormattingEnabled = true;
            this.comboBoxGenre2.Location = new System.Drawing.Point(441, 120);
            this.comboBoxGenre2.Name = "comboBoxGenre2";
            this.comboBoxGenre2.Size = new System.Drawing.Size(323, 24);
            this.comboBoxGenre2.TabIndex = 2;
            // 
            // radioButtonYes2
            // 
            this.radioButtonYes2.AutoSize = true;
            this.radioButtonYes2.Location = new System.Drawing.Point(441, 175);
            this.radioButtonYes2.Name = "radioButtonYes2";
            this.radioButtonYes2.Size = new System.Drawing.Size(108, 20);
            this.radioButtonYes2.TabIndex = 3;
            this.radioButtonYes2.TabStop = true;
            this.radioButtonYes2.Text = "Есть скидка";
            this.radioButtonYes2.UseVisualStyleBackColor = true;
            // 
            // radioButtonNo2
            // 
            this.radioButtonNo2.AutoSize = true;
            this.radioButtonNo2.Location = new System.Drawing.Point(438, 220);
            this.radioButtonNo2.Name = "radioButtonNo2";
            this.radioButtonNo2.Size = new System.Drawing.Size(101, 20);
            this.radioButtonNo2.TabIndex = 4;
            this.radioButtonNo2.TabStop = true;
            this.radioButtonNo2.Text = "Нет скидки";
            this.radioButtonNo2.UseVisualStyleBackColor = true;
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(435, 268);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(129, 42);
            this.buttonSave.TabIndex = 5;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(596, 268);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(163, 54);
            this.buttonCancel.TabIndex = 6;
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.radioButtonNo2);
            this.Controls.Add(this.radioButtonYes2);
            this.Controls.Add(this.comboBoxGenre2);
            this.Controls.Add(this.comboBoxAuthor2);
            this.Controls.Add(this.textTitle2);
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textTitle2;
        private System.Windows.Forms.ComboBox comboBoxAuthor2;
        private System.Windows.Forms.ComboBox comboBoxGenre2;
        private System.Windows.Forms.RadioButton radioButtonYes2;
        private System.Windows.Forms.RadioButton radioButtonNo2;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonCancel;
    }

}