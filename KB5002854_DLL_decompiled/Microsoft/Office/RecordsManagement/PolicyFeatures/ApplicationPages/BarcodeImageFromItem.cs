using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Reflection;
using System.Web.UI;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures.ApplicationPages;

public class BarcodeImageFromItem : LayoutsPageBase
{
	private const string strParamList = "list";

	private const string strParamDoc = "doc";

	private const string strParamSample = "sample";

	private const string strParamId = "id";

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		Image image = null;
		image = ((((Control)(object)this).Page.Request.Params.Get("sample") == null) ? GetDocBarcodeImage() : GetSampleBarcodeImage());
		if (image == null)
		{
			((Page)this).Response.StatusCode = 400;
			return;
		}
		((Page)this).Response.ContentType = "image/gif";
		image.Save(((Page)this).Response.OutputStream, ImageFormat.Gif);
	}

	private Image GetDocBarcodeImage()
	{
		Image result = null;
		SPListItem val = SpitemFromContext();
		if (val != null)
		{
			result = Barcode.GetBarcodeImage(val);
		}
		return result;
	}

	private Image GetSampleBarcodeImage()
	{
		Image result = null;
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPSite site = contextWeb.Site;
		if (site != null)
		{
			string id = ((Control)(object)this).Page.Request.Params.Get("id");
			PolicyResource policyResource = PolicyCatalog.FeatureList[Barcode.PolicyId].ResourceList[id];
			Assembly assembly = null;
			Type type = null;
			assembly = Assembly.Load(policyResource.AssemblyName);
			type = assembly.GetType(policyResource.ClassName, throwOnError: true, ignoreCase: false);
			object obj = Activator.CreateInstance(type);
			IBarcodeGenerator barcodeGenerator = (IBarcodeGenerator)obj;
			result = barcodeGenerator.GetSampleBarcodeImage(site);
		}
		return result;
	}

	private SPListItem SpitemFromContext()
	{
		if (!string.IsNullOrEmpty(((Control)(object)this).Page.Request.Params["id"]))
		{
			SPItem item = SPContext.Current.Item;
			return (SPListItem)(object)((item is SPListItem) ? item : null);
		}
		string g = ((Control)(object)this).Page.Request.Params.Get("list");
		string text = ((Control)(object)this).Page.Request.Params.Get("doc");
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				Guid guid = new Guid(text);
				Guid guid2 = new Guid(g);
				SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
				SPUtility.EnsureAuthentication(contextWeb);
				SPList val = contextWeb.Lists[guid2];
				return val.GetItemByUniqueId(guid);
			}
			catch
			{
			}
		}
		return null;
	}
}
