public partial class Form1 : Form
{
    int inputPertama = 0;
    string operasi = "";
    bool isOperasiDitekan = false;

    public Form1()
    {
        InitializeComponent();
    }

    private void btnAngka_Click(object sender, EventArgs e)
    {
        Button tombol = (Button)sender;

        if (isOperasiDitekan)
        {
            labelOutput.Text = "";
            isOperasiDitekan = false;
        }

        labelOutput.Text += tombol.Text;
    }

    private void btnTambah_Click(object sender, EventArgs e)
    {
        inputPertama = int.Parse(labelOutput.Text);
        operasi = "+";
        isOperasiDitekan = true;
    }

    private void btnSamaDengan_Click(object sender, EventArgs e)
    {
        int inputKedua = int.Parse(labelOutput.Text);
        int hasil = 0;

        if (operasi == "+")
        {
            hasil = inputPertama + inputKedua;
        }

        labelOutput.Text = hasil.ToString();
        inputPertama = hasil;
    }
}