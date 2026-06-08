using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Discovery.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class EDiscoveryQueryStatistics : UserControl, INamingContainer
{
	private static class NullableLongSerializer
	{
		public static string Serialize(long? number)
		{
			if (number.HasValue && !(number < 0))
			{
				return number.Value.ToString(CultureInfo.InvariantCulture);
			}
			return "";
		}

		public static long? Deserialize(string serialized)
		{
			long? result = null;
			if (!string.IsNullOrWhiteSpace(serialized) && long.TryParse(serialized, NumberStyles.None, CultureInfo.InvariantCulture, out var result2))
			{
				result = result2;
			}
			return result;
		}
	}

	protected LinkButton RefreshLink;

	protected Label ItemCountLabel;

	protected Label TotalSizeLabel;

	protected HiddenField ItemCountHiddenField;

	protected HiddenField TotalSizeHiddenField;

	protected PlaceHolder PreviewPlaceholder;

	public long? ItemCount
	{
		get
		{
			return NullableLongSerializer.Deserialize(ItemCountHiddenField.Value);
		}
		set
		{
			ItemCountHiddenField.Value = NullableLongSerializer.Serialize(value);
		}
	}

	public long? TotalSize
	{
		get
		{
			return NullableLongSerializer.Deserialize(TotalSizeHiddenField.Value);
		}
		set
		{
			TotalSizeHiddenField.Value = NullableLongSerializer.Serialize(value);
		}
	}

	public string Query { get; set; }

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		updateNumericLabel(TotalSizeLabel, TotalSize, "{0} bytes");
		updateNumericLabel(ItemCountLabel, ItemCount, "{0} items");
	}

	private static void updateNumericLabel(Label label, long? value, string unitsFormat)
	{
		label.Text = (value.HasValue ? string.Format(CultureInfo.CurrentCulture, unitsFormat, new object[1] { value.Value }) : "--");
	}

	protected void RefreshLink_Click(object sender, EventArgs args)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		long? num = null;
		long? itemCount = null;
		try
		{
			KeywordQuery val = new KeywordQuery(SPContext.Current.Site);
			((Query)val).QueryText = Query;
			((Query)val).RowLimit = 10000;
			val.SelectProperties.Add("path");
			val.SelectProperties.Add("size");
			DiscoveryHelper.PopulateDiscoveryQueryDefaults(val);
			SearchExecutor val2 = new SearchExecutor();
			ResultTableCollection val3 = val2.ExecuteQuery((Query)(object)val);
			IEnumerable<ResultTable> enumerable = val3.Filter("TableType", KnownTableTypes.RelevantResults);
			itemCount = enumerable.Sum((ResultTable rt) => rt.TotalRows);
			num = 0L;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (ResultTable item in enumerable)
			{
				DataTableReader dataTableReader = item.Table.CreateDataReader();
				while (dataTableReader.Read())
				{
					object value = dataTableReader["size"];
					try
					{
						num += Convert.ToInt64(value, CultureInfo.InvariantCulture);
					}
					catch (FormatException)
					{
					}
					catch (InvalidCastException)
					{
					}
					catch (OverflowException)
					{
					}
					stringBuilder.Append(SPHttpUtility.HtmlEncode(dataTableReader["path"].ToString()));
					stringBuilder.Append("<br />");
				}
			}
			PreviewPlaceholder.Controls.Clear();
			PreviewPlaceholder.Controls.Add(new LiteralControl(stringBuilder.ToString()));
			TotalSize = num;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(631054u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Failed to update query statistics.\n{0}", ex4.Message);
		}
		ItemCount = itemCount;
		TotalSize = num;
	}
}
