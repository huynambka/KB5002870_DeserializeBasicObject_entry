namespace AngleSharp.Services;

public interface ICookieProvider
{
	string GetCookie(string origin);

	void SetCookie(string origin, string value);
}
