using System;
using System.Drawing;
using System.Windows.Forms;

namespace world_execute_me
{
    public partial class LoveQuiz : Form
    {
        private static LoveQuiz activeForm;

        private readonly string[] questions =
        {
            "love == null ?",
            "if (you) { return",
            "while(alone) {",
            "catch (Heartbreak e) {",
            "assert(happy == true);"
        };

        private readonly string[] optionA =
        {
            "A. true",
            "A. me; }",
            "A. wait(); }",
            "A. ignore(); }",
            "A. passed"
        };

        private readonly string[] optionB =
        {
            "B. false",
            "B. null; }",
            string.Empty,
            string.Empty,
            "B. failed"
        };

        public LoveQuiz()
        {
            InitializeComponent();
            activeForm = this;
        }

        public static void ShowQuestion(int index)
        {
            if (activeForm == null || activeForm.IsDisposed || index < 0 || index >= activeForm.questions.Length)
            {
                return;
            }

            activeForm.questionNumberLabel.Text = "Question " + (index + 1) + "/" + activeForm.questions.Length;
            activeForm.questionLabel.Text = activeForm.questions[index];
            activeForm.optionARadioButton.Text = activeForm.optionA[index];
            activeForm.optionBRadioButton.Text = activeForm.optionB[index];
            activeForm.optionBRadioButton.Visible = !string.IsNullOrEmpty(activeForm.optionB[index]);
            activeForm.optionARadioButton.Checked = false;
            activeForm.optionBRadioButton.Checked = false;
            activeForm.feedbackLabel.Text = string.Empty;
            activeForm.ResetColors();
        }

        public static void ShowAnswer(int index)
        {
            if (activeForm == null || activeForm.IsDisposed)
            {
                return;
            }

            bool isCorrect = index != 4;
            activeForm.optionARadioButton.Checked = index == 1 || index == 2 || index == 3;
            activeForm.optionBRadioButton.Checked = index == 0 || index == 4;
            activeForm.feedbackLabel.ForeColor = isCorrect ? Color.LimeGreen : Color.Red;
            activeForm.feedbackLabel.Text = isCorrect ? "Your Right!" : "You got it wrong.";
        }

        public static void ShowNullState()
        {
            if (activeForm == null || activeForm.IsDisposed)
            {
                return;
            }

            activeForm.questionNumberLabel.Text = "null";
            activeForm.questionLabel.Text = "null";
            activeForm.optionARadioButton.Text = "null";
            activeForm.optionBRadioButton.Text = "null";
            activeForm.optionBRadioButton.Visible = true;
            activeForm.feedbackLabel.Text = "null";
            activeForm.questionNumberLabel.ForeColor = Color.Red;
            activeForm.questionLabel.ForeColor = Color.Red;
            activeForm.optionARadioButton.ForeColor = Color.Red;
            activeForm.optionBRadioButton.ForeColor = Color.Red;
            activeForm.feedbackLabel.ForeColor = Color.Red;
        }

        public static void CloseActive()
        {
            if (activeForm != null && !activeForm.IsDisposed)
            {
                activeForm.Close();
            }
        }

        private void ResetColors()
        {
            questionNumberLabel.ForeColor = SystemColors.ControlText;
            questionLabel.ForeColor = SystemColors.ControlText;
            optionARadioButton.ForeColor = SystemColors.ControlText;
            optionBRadioButton.ForeColor = SystemColors.ControlText;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (activeForm == this)
            {
                activeForm = null;
            }

            base.OnFormClosed(e);
        }
    }
}
