namespace Microsoft.SharePoint.Client;

public interface IClientValue
{
	T ConvertTo<T>();
}
