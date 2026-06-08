namespace Microsoft.Web.Design.Interop;

public interface IFPACDataObjectService
{
	string GetHtmlFromDataObject(object dataObject);

	bool IsDataObjectSupported(object dataObject);
}
