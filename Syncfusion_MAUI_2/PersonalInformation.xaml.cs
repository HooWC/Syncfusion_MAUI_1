using System.ComponentModel.DataAnnotations;

namespace Syncfusion_MAUI_2;

public partial class PersonalInformation : ContentPage
{
	public PersonalInformation()
	{
		InitializeComponent();
	}

    private void saveButton_Clicked(object sender, EventArgs e)
    {
        this.dataForm.Validate();
    }
}

public enum Gender
{
    Male,
    Female,
    Other
}

public class ContactInfo
{
	[Display(Name = "First Name", GroupName = "Name")]
    [Required(AllowEmptyStrings = false, ErrorMessage = "First Name should not be empty")]
    [StringLength(10, ErrorMessage = "Name should not exceed 10 characters.")]
	public string? Name { get; set; }

    [Display(Name = "Last Name", GroupName = "Name")]
    public string? LastName { get; set; }

    [Display(Name = "Password", GroupName = "Name")]
    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [Display(Name = "Gender", GroupName = "Name")]
    public Gender Gender { get; set; }

    [Display(Name = "Land Line", GroupName = "Phone")]
    public string? ContactNumber {  get; set; }

    [Display(Name = "Mobile", GroupName = "Phone")]
    public string? Email {  get; set; }

    [Display(GroupName = "Address Details")]
    public string? Address { get; set; }

    [Display(GroupName = "Address Details")]
    public string? City { get; set; }

    [Display(GroupName = "Address Details")]
    public string? Region { get; set; }

    [Display(GroupName = "Address Details")]
    public string? PostalCode { get; set; }

    [Display(GroupName = "Address Details")]
    public string? Country { get; set; }

    [Display(GroupName = "Address Details")]
    public string? Phone { get; set; }

    [Display(GroupName = "Address Details")]
    public string? Fax { get; set; }
}

public class DataFormViewModel
{
	public ContactInfo ContactInfo { get; set; }

	public DataFormViewModel()
	{
		this.ContactInfo = new ContactInfo();
	}
}