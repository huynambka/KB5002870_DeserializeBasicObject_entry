namespace Cobalt;

public class BasicCobaltUser : CobaltUser
{
	private const string AnonymousUser = "Anonymous User";

	private const string AnonymousLogin = "DOMAIN/Anonymous";

	public static readonly BasicCobaltUser Anonymous = new BasicCobaltUser(null, "Anonymous User", null, null, null, "DOMAIN/Anonymous", null);

	private readonly string _department;

	private readonly string _title;

	private readonly string _samAccountName;

	private readonly string _displayName;

	private readonly string _email;

	private readonly string _login;

	private readonly string _sipAddress;

	public override string Department => _department;

	public override string Title => _title;

	public override string SamAccountName => _samAccountName;

	public override string DisplayName => _displayName;

	public override string Email => _email;

	public override string Login => _login;

	public override string SipAddress => _sipAddress;

	public BasicCobaltUser(string email, string displayName, string samAccountName, string title, string department, string login, string sipAddress)
	{
		_department = department;
		_title = title;
		_samAccountName = samAccountName;
		_displayName = displayName;
		_email = email;
		_login = login;
		_sipAddress = sipAddress;
	}
}
