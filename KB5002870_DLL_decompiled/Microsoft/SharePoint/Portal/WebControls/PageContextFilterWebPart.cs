using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PageContextFilterWebPart : ContextFilterWebPart
{
	private Guid pageFieldGuid;

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public Guid PageFieldGuid
	{
		get
		{
			return pageFieldGuid;
		}
		set
		{
			pageFieldGuid = value;
		}
	}

	public override bool FilterConfigured
	{
		get
		{
			if (base.FilterConfigured)
			{
				return pageFieldGuid != Guid.Empty;
			}
			return false;
		}
	}

	protected override string DesignTimeHtml
	{
		get
		{
			string title;
			try
			{
				title = SPContext.Current.List.Fields[pageFieldGuid].Title;
			}
			catch (ArgumentException ex)
			{
				LogFieldRemovedException(ex);
				base.MessagePanel.AddMessage(MessageKind.Error, htmlEncode: false, WCUtil.Text(LocStringId.Filter_FieldPossiblyRemoved, pageFieldGuid));
				return WCUtil.Text(false, LocStringId.Filters_PageContextDesignTimeTextFormat, WCUtil.Text(htmlEncode: false, LocStringId.Filter_RemovedField));
			}
			return WCUtil.Text(false, LocStringId.Filters_PageContextDesignTimeTextFormat, title);
		}
	}

	protected override string[] GetRawFilterValues()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		string[] result = null;
		if (pageFieldGuid != Guid.Empty)
		{
			SPListItem listItem = SPContext.Current.ListItem;
			if (listItem != null)
			{
				try
				{
					SPField val = SPContext.Current.List.Fields[pageFieldGuid];
					return FieldValueToStringArray(listItem[pageFieldGuid], val.Type);
				}
				catch (ArgumentException ex)
				{
					LogFieldRemovedException(ex);
				}
			}
		}
		return result;
	}

	protected override void AddCustomEditorControls(ICustomEditorPart customEditorPart)
	{
		base.AddCustomEditorControls(customEditorPart);
		ControlCollection controlCollection = customEditorPart.EnsureGrouping(string.Empty);
		controlCollection.Add(new PageValueColumnEditor());
	}

	private void LogFieldRemovedException(ArgumentException ex)
	{
		ULS.SendExceptionTag(962753141u, ULSCat.msoulscat_SPS_BusinessData, ex, "The page field with GUID " + pageFieldGuid.ToString("D") + " could not be found. It may have been removed.");
	}

	private static string[] FieldValueToStringArray(object o, SPFieldType type)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		if (o == null)
		{
			return null;
		}
		if (o is string text)
		{
			if ((int)type == 15 && text.StartsWith(";#", StringComparison.Ordinal) && text.EndsWith(";#", StringComparison.Ordinal))
			{
				return text.Split(new string[1] { ";#" }, StringSplitOptions.RemoveEmptyEntries);
			}
			return new string[1] { text };
		}
		if (o is string[] result)
		{
			return result;
		}
		Type type2 = o.GetType();
		TypeConverter converter = TypeDescriptor.GetConverter(typeof(string));
		if (converter.CanConvertFrom(type2))
		{
			return new string[1] { (string)converter.ConvertFrom(null, CultureInfo.InvariantCulture, o) };
		}
		converter = TypeDescriptor.GetConverter(typeof(string[]));
		if (converter.CanConvertFrom(type2))
		{
			return (string[])converter.ConvertFrom(null, CultureInfo.InvariantCulture, o);
		}
		return new string[1] { o.ToString() };
	}
}
