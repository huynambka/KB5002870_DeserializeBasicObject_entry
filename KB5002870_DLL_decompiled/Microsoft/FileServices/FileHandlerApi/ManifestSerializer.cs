using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.FileServices.FileHandlerApi;

internal static class ManifestSerializer
{
	private static JavaScriptSerializer javascriptSerializer = new JavaScriptSerializer();

	internal static string Serialize(IEnumerable<ServicePrincipal> servicePrincipals)
	{
		string text = null;
		int num = 0;
		foreach (ServicePrincipal servicePrincipal in servicePrincipals)
		{
			Collection<AddIn> collection = ((IDirectoryObjectAttribute)((DirectoryObject)servicePrincipal).GetProperty(ServicePrincipal.BuiltInSchema.Properties.AddIns)).Value as Collection<AddIn>;
			string text2 = (((IDirectoryObjectAttribute)((DirectoryObject)servicePrincipal).GetProperty(ServicePrincipal.BuiltInSchema.Properties.AppDisplayName)).Value as string) ?? string.Empty;
			string text3 = (((IDirectoryObjectAttribute)((DirectoryObject)servicePrincipal).GetProperty(ServicePrincipal.BuiltInSchema.Properties.AppPrincipalId)).Value as string) ?? string.Empty;
			if (collection == null)
			{
				continue;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (AddIn item in collection)
			{
				stringBuilder.Append("{");
				stringBuilder.Append("\"appId\":\"" + text3 + "\",");
				stringBuilder.Append("\"displayName\":\"" + text2 + "\",");
				stringBuilder.Append(string.Concat("\"addInId\":\"", item.Id, "\","));
				stringBuilder.Append("\"type\":\"" + item.AddInType + "\",");
				stringBuilder.Append("\"properties\":" + javascriptSerializer.Serialize(item.AddInProperties));
				stringBuilder.Append("}");
				text = ((text == null) ? stringBuilder.ToString() : (text + "," + stringBuilder.ToString()));
				num++;
				stringBuilder.Clear();
			}
		}
		ULS.SendTraceTag(23632073u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Number of addins : {0}", new object[1] { num });
		return "[" + text + "]";
	}
}
