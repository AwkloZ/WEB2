namespace lab8;

public partial class Page1 : ContentPage
{
	public Page1()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
        DisplayAlert("Alert","you have entered\n\n" +txt1.Text + "\n" +   txt2.Text + "\n" +Convert.ToString(dpick.Date) + "\n" + picker.Items[picker.SelectedIndex],"ok");
    }
}