using System.Text;

namespace TrithemiusCipher
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // e_i = (p_i + i) mode 26
        private string Encrypt(string input)
        {
            var output = new StringBuilder();

            for (int i = 0; i < input.Length; i++)
            {
                var letter = input[i];

                if (char.IsLetter(letter))
                {
                    var offset = char.IsUpper(letter) ? 'A' : 'a';
                    int shift = i % 26;

                    var position = letter - offset;

                    var encrypted = (char)(((position + shift) % 26) + offset);

                    output.Append(encrypted);
                }
                else
                {
                    output.Append(letter);
                }
            }

            return output.ToString();
        }

        // p_i = (e_i - i + 26) mod 26
        private string Decrypt(string input)
        {
            var output = new StringBuilder();

            for (int i = 0; i < input.Length; i++)
            {
                var letter = input[i];

                if (char.IsLetter(letter))
                {
                    var offset = char.IsUpper(letter) ? 'A' : 'a';
                    var shift = i % 26;

                    var position = letter - offset;

                    var decrypted = (char)(((position - shift + 26) % 26) + offset);

                    output.Append(decrypted);
                }
                else
                {
                    output.Append(letter);
                }
            }

            return output.ToString();
        }

        private void buttonEncrypt_Click(object sender, EventArgs e)
        {
            var output = Encrypt(textBoxToEncrypt.Text);
            textBoxEncrypted.Text = output;
        }

        private void buttonDecrypt_Click(object sender, EventArgs e)
        {
            var output = Decrypt(textBoxToDecrypt.Text);
            textBoxDecrypted.Text = output;
        }
    }
}
