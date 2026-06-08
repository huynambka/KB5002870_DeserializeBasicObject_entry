using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.PerformancePoint.Scorecards.ServerCommon.Extensions.Client;
using Microsoft.PerformancePoint.Scorecards.Store.Migration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

[CLSCompliant(false)]
public class ExportDashboard : LayoutsPageBase
{
	[DataContract]
	private class ExportOperationRequest
	{
		[DataMember]
		internal string Operation { get; set; }

		[DataMember]
		internal string ItemUrl { get; set; }

		[DataMember]
		internal HashSet<ContentMigrationItem> CurrentSelections { get; set; }
	}

	[DataContract]
	private class ExportOperationResult
	{
		[DataMember]
		private bool IsMissingDependencies { get; set; }

		[DataMember]
		private List<ExportMigrationItem> NewItems { get; set; }

		[DataMember]
		private HashSet<ContentMigrationItem> CurrentSelections { get; set; }

		[DataMember]
		internal string ErrorMessage { get; set; }

		public ExportOperationResult(List<ExportMigrationItem> newItems, HashSet<ContentMigrationItem> existingSelections, bool isMissingDependencies = false)
		{
			NewItems = newItems;
			CurrentSelections = existingSelections;
			IsMissingDependencies = isMissingDependencies;
		}

		public ExportOperationResult()
		{
		}
	}

	[DataContract]
	private class ExportMigrationItem
	{
		private readonly ContentMigrationItem _contentMigrationItem;

		[DataMember]
		public string ItemType
		{
			get
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				return Enum.GetName(typeof(ContentItemType), _contentMigrationItem.ItemType);
			}
			set
			{
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				_contentMigrationItem.ItemType = (ContentItemType)Enum.Parse(typeof(ContentItemType), value);
			}
		}

		[DataMember]
		public string RelativeUrl
		{
			get
			{
				return _contentMigrationItem.RelativeUrl;
			}
			set
			{
				_contentMigrationItem.RelativeUrl = value;
			}
		}

		[DataMember]
		public string Title
		{
			get
			{
				return _contentMigrationItem.Title;
			}
			set
			{
				_contentMigrationItem.Title = value;
			}
		}

		[DataMember]
		public string Description
		{
			get
			{
				return _contentMigrationItem.Description;
			}
			set
			{
				_contentMigrationItem.Description = value;
			}
		}

		[DataMember]
		public string Image { get; set; }

		[DataMember]
		public string Action { get; set; }

		public ExportMigrationItem(ContentMigrationItem contentMigrationItem)
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			_contentMigrationItem = contentMigrationItem;
			string imageUri = GetImageUri(contentMigrationItem);
			Image = string.Format(CultureInfo.InvariantCulture, "<img src='{0}' alt='{1}' />", new object[2] { imageUri, _contentMigrationItem.ItemType });
			Action = "<a href=\"\" onclick=\"ExportItems.removeItem(event); return false;\">Remove</a>";
		}
	}

	private readonly List<Uri> _initialSelections = new List<Uri>();

	private Uri _siteUri;

	protected HtmlGenericControl ExportSettingsPanelSrv;

	protected TextBox DestinationFileName;

	protected AssetUrlSelector ExportItemSelector;

	protected HtmlGenericControl ExportFailedPanel;

	protected string MigrationSelections
	{
		get
		{
			using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			using HtmlTextWriter htmlTextWriter = ((Page)(object)this).CreateHtmlTextWriter((TextWriter)stringWriter);
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Thead);
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
			RenderHeaderCell(htmlTextWriter, "Type");
			RenderHeaderCell(htmlTextWriter, "Name");
			RenderHeaderCell(htmlTextWriter, "Description");
			RenderHeaderCell(htmlTextWriter, "Actions");
			htmlTextWriter.RenderEndTag();
			htmlTextWriter.RenderEndTag();
			return stringWriter.ToString();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_013b: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		_siteUri = new Uri(SPContext.Current.Site.Url);
		if (((Page)this).Request.Headers["IsAjax"] != null)
		{
			if (!SPUtility.ValidateFormDigest())
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
			}
			ExportOperationRequest exportOperationRequest = JsonExtensions.FromJson<ExportOperationRequest>(((Page)this).Request.Form["op"]);
			ExportOperationResult exportOperationResult;
			try
			{
				exportOperationResult = exportOperationRequest.Operation switch
				{
					"AddItem" => AddItem(exportOperationRequest), 
					"RemoveItem" => RemoveItem(exportOperationRequest), 
					"Export" => Export(exportOperationRequest), 
					_ => throw new InvalidOperationException(), 
				};
			}
			catch (Exception ex)
			{
				ExportOperationResult exportOperationResult2 = new ExportOperationResult();
				exportOperationResult2.ErrorMessage = ex.Message;
				exportOperationResult = exportOperationResult2;
			}
			((Page)this).Response.ContentType = "application/json";
			((Page)this).Response.ContentEncoding = Encoding.UTF8;
			((Page)this).Response.Write(JsonExtensions.ToJson((object)exportOperationResult));
			((Page)this).Response.End();
		}
		else if (!((Page)this).IsPostBack)
		{
			try
			{
				DoInitialPageLoad();
			}
			catch (BpmException ex2)
			{
				BpmException ex3 = ex2;
				ShowFatalError(((Exception)(object)ex3).Message);
			}
			((Page)this).SetFocus((Control)DestinationFileName);
		}
	}

	private void ShowFatalError(string displayMessage)
	{
		ShowHideControl(ExportSettingsPanelSrv, show: false);
		ShowHideControl(ExportFailedPanel, show: true);
		ExportFailedPanel.InnerHtml = "<img src=\"/_layouts/15/PPSWebParts/RedX16.png\"/>" + string.Format(CultureInfo.CurrentCulture, WebControlsResources.GetString("Migrate.ExportFailed"), new object[1] { displayMessage });
	}

	private void DoInitialPageLoad()
	{
		DestinationFileName.Text = string.Empty;
		Uri uri = LoadInitialSelectionsFromRequest();
		if (uri != null)
		{
			string text = Helper.CombineUrls(uri.ToString(), string.Format(CultureInfo.InvariantCulture, "{0}.cmp", new object[1] { WebControlsResources.GetString("Migrate.DefaultExportFileName") }));
			DestinationFileName.Text = text;
		}
		SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), "InitialSelections", string.Format(CultureInfo.InvariantCulture, "var ppsInitialSelections = {0};", new object[1] { JsonExtensions.ToJson((object)_initialSelections) }));
		SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), "MigrationSelections", string.Format(CultureInfo.InvariantCulture, "var ppsMigrationSelections = {0};", new object[1] { JsonExtensions.ToJson((object)new HashSet<ContentMigrationItem>()) }));
		ExportItemSelector.DefaultOpenLocationUrl = _siteUri.ToString();
		ExportItemSelector.DefaultToLastUsedLocation = true;
		ExportItemSelector.AllowExternalUrls = false;
		ExportItemSelector.AutoPostBack = false;
		ExportItemSelector.AssetPickerButtonVisible = false;
		ExportItemSelector.AssetUrlTextBoxVisible = false;
		ExportItemSelector.IsUrlRequired = false;
		ExportItemSelector.ValidateUrl = false;
		ExportItemSelector.ClientCallback = "OnExportItemSelected";
	}

	private static ExportOperationResult RemoveItem(ExportOperationRequest operationRequest)
	{
		HashSet<ContentMigrationItem> currentSelections = operationRequest.CurrentSelections;
		currentSelections.RemoveWhere((ContentMigrationItem item) => item.RelativeUrl == operationRequest.ItemUrl);
		return new ExportOperationResult(null, currentSelections);
	}

	private ExportOperationResult AddItem(ExportOperationRequest operationRequest)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		_siteUri = new Uri(SPContext.Current.Site.Url);
		ContentExporter val = new ContentExporter(_siteUri);
		string[] source = operationRequest.ItemUrl.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
		List<Uri> list = source.Select((string item) => new Uri(InternalHelper.ReformatLocation(item), UriKind.Relative)).ToList();
		HashSet<ContentMigrationItem> dependentItems = val.GetDependentItems(list);
		bool isMissingDependencies = dependentItems.Any((ContentMigrationItem newItem) => (int)newItem.ItemType == 10);
		dependentItems.RemoveWhere((ContentMigrationItem migrationItem) => string.IsNullOrEmpty(migrationItem.RelativeUrl));
		HashSet<ContentMigrationItem> currentSelections = operationRequest.CurrentSelections;
		currentSelections.UnionWith(dependentItems);
		List<ExportMigrationItem> newItems = dependentItems.Select((ContentMigrationItem item) => new ExportMigrationItem(item)).ToList();
		return new ExportOperationResult(newItems, currentSelections, isMissingDependencies);
	}

	private ExportOperationResult Export(ExportOperationRequest operationRequest)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		HashSet<ContentMigrationItem> currentSelections = operationRequest.CurrentSelections;
		if (currentSelections == null)
		{
			return new ExportOperationResult(null, null);
		}
		ContentExporter val = new ContentExporter(_siteUri);
		SQMRecorder.RecordExportOperationType((MigrationInterfaceType)0);
		val.ExportContents((ISet<ContentMigrationItem>)currentSelections, operationRequest.ItemUrl);
		return new ExportOperationResult(null, currentSelections);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "AddItemToExport", string.Format(CultureInfo.InvariantCulture, "function AddItemToExport() {{ ExportItems.showLoadingCount(true); {0}; ExportItems.showLoadingCount(false); return false; }};", new object[1] { ExportItemSelector.GetClientLaunchPickerReference() }));
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "InitExportItems", "ExportItems.initPageItems();");
	}

	private static void RenderHeaderCell(HtmlTextWriter htmlWriter, string cellValue)
	{
		htmlWriter.RenderBeginTag(HtmlTextWriterTag.Th);
		htmlWriter.Write(cellValue);
		htmlWriter.RenderEndTag();
	}

	private static string GetIconPath(string filePath)
	{
		return string.Format(CultureInfo.InvariantCulture, "/_layouts/15/images/{0}", new object[1] { SPUtility.MapToIcon(SPContext.Current.Web, filePath, string.Empty, (IconSize)0) });
	}

	private static string GetImageUri(ContentMigrationItem migrationItem)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected I4, but got Unknown
		ContentItemType itemType = migrationItem.ItemType;
		return (int)itemType switch
		{
			0 => "/_layouts/images/fcofilter.png", 
			1 => "/_layouts/images/fcoreportview.png", 
			2 => "/_layouts/images/fcoscorecard.png", 
			3 => "/_layouts/images/fcokpi.png", 
			4 => "/_layouts/images/fcoindicator.png", 
			5 => "/_layouts/images/fcodatasource.png", 
			6 => "/_layouts/images/fcodashboard.png", 
			7 => "/_layouts/images/ichtm.gif", 
			8 => GetIconPath(migrationItem.RelativeUrl), 
			9 => "/_layouts/images/folder.gif", 
			_ => "/_layouts/images/icgen.gif", 
		};
	}

	private static void ShowHideControl(HtmlGenericControl control, bool show)
	{
		if (show)
		{
			control.Style.Remove("display");
		}
		else
		{
			control.Style.Add("display", "none");
		}
	}

	private Uri LoadInitialSelectionsFromRequest()
	{
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		Uri result = null;
		if (((Page)this).Request.QueryString["ExportUrls"] != null && ((Page)this).Request.QueryString["source"] != null)
		{
			try
			{
				string g = ((Page)this).Request.QueryString["source"];
				string text = ((Page)this).Request.QueryString["ExportUrls"];
				string[] array = text.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
				SPList val = SPContext.Current.Web.Lists[new Guid(g)];
				if (val != null)
				{
					string uriString = SPContext.Current.Web.Url.TrimEnd('/') + "/";
					if (val is SPDocumentLibrary)
					{
						result = new Uri(new Uri(uriString), ((object)val.RootFolder).ToString() + "/");
					}
					string[] array2 = array;
					foreach (string s in array2)
					{
						SPListItem itemById = val.GetItemById(int.Parse(s, CultureInfo.InvariantCulture));
						if (itemById != null)
						{
							string text2 = "";
							if (!itemById.Web.ServerRelativeUrl.Equals("/"))
							{
								text2 = itemById.Web.ServerRelativeUrl;
							}
							_initialSelections.Add(new Uri(text2 + "/" + itemById.Url, UriKind.Relative));
						}
					}
				}
			}
			catch (ArgumentException ex)
			{
				Logger.Error((object)WebControlsResources.GetString("Migrate.ExportItemNotFound"), (Exception)ex);
				throw new BpmException(WebControlsResources.GetString("Migrate.ExportItemNotFound"));
			}
			return result;
		}
		throw new BpmException(WebControlsResources.GetString("Migrate.NoItemsToExport"));
	}
}
