using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F59 RID: 12121
	[ClientCallableType(Name = "TileData", ServerTypeId = "{9786D53B-4147-4e57-9D94-1D9F335D42B3}", ValueObject = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class TileData
	{
		// Token: 0x1700977B RID: 38779
		// (get) Token: 0x0601D631 RID: 120369 RVA: 0x00A1BC6F File Offset: 0x00A19E6F
		// (set) Token: 0x0601D632 RID: 120370 RVA: 0x00A1BC77 File Offset: 0x00A19E77
		[ClientCallableProperty]
		public int ID { get; set; }

		// Token: 0x1700977C RID: 38780
		// (get) Token: 0x0601D633 RID: 120371 RVA: 0x00A1BC80 File Offset: 0x00A19E80
		// (set) Token: 0x0601D634 RID: 120372 RVA: 0x00A1BC88 File Offset: 0x00A19E88
		[ClientCallableProperty]
		public string Title { get; set; }

		// Token: 0x1700977D RID: 38781
		// (get) Token: 0x0601D635 RID: 120373 RVA: 0x00A1BC91 File Offset: 0x00A19E91
		// (set) Token: 0x0601D636 RID: 120374 RVA: 0x00A1BC99 File Offset: 0x00A19E99
		[ClientCallableProperty]
		public string BackgroundImageLocation { get; set; }

		// Token: 0x1700977E RID: 38782
		// (get) Token: 0x0601D637 RID: 120375 RVA: 0x00A1BCA2 File Offset: 0x00A19EA2
		// (set) Token: 0x0601D638 RID: 120376 RVA: 0x00A1BCAA File Offset: 0x00A19EAA
		[ClientCallableProperty]
		public IEnumerable<string> BackgroundCollageImageLocations { get; set; }

		// Token: 0x1700977F RID: 38783
		// (get) Token: 0x0601D639 RID: 120377 RVA: 0x00A1BCB3 File Offset: 0x00A19EB3
		// (set) Token: 0x0601D63A RID: 120378 RVA: 0x00A1BCBB File Offset: 0x00A19EBB
		[ClientCallableProperty]
		public string BodyText { get; set; }

		// Token: 0x17009780 RID: 38784
		// (get) Token: 0x0601D63B RID: 120379 RVA: 0x00A1BCC4 File Offset: 0x00A19EC4
		// (set) Token: 0x0601D63C RID: 120380 RVA: 0x00A1BCCC File Offset: 0x00A19ECC
		[ClientCallableProperty]
		public string Description { get; set; }

		// Token: 0x17009781 RID: 38785
		// (get) Token: 0x0601D63D RID: 120381 RVA: 0x00A1BCD5 File Offset: 0x00A19ED5
		// (set) Token: 0x0601D63E RID: 120382 RVA: 0x00A1BCDD File Offset: 0x00A19EDD
		[ClientCallableProperty]
		public string LinkLocation { get; set; }

		// Token: 0x17009782 RID: 38786
		// (get) Token: 0x0601D63F RID: 120383 RVA: 0x00A1BCE6 File Offset: 0x00A19EE6
		// (set) Token: 0x0601D640 RID: 120384 RVA: 0x00A1BCEE File Offset: 0x00A19EEE
		public TileLaunchBehavior LaunchBehavior { get; set; }

		// Token: 0x17009783 RID: 38787
		// (get) Token: 0x0601D641 RID: 120385 RVA: 0x00A1BCF7 File Offset: 0x00A19EF7
		// (set) Token: 0x0601D642 RID: 120386 RVA: 0x00A1BCFF File Offset: 0x00A19EFF
		[ClientCallableProperty]
		public int TileOrder { get; set; }

		// Token: 0x17009784 RID: 38788
		// (get) Token: 0x0601D643 RID: 120387 RVA: 0x00A1BD08 File Offset: 0x00A19F08
		// (set) Token: 0x0601D644 RID: 120388 RVA: 0x00A1BD10 File Offset: 0x00A19F10
		public int BackgroundImageClusterLeft { get; set; }

		// Token: 0x17009785 RID: 38789
		// (get) Token: 0x0601D645 RID: 120389 RVA: 0x00A1BD19 File Offset: 0x00A19F19
		// (set) Token: 0x0601D646 RID: 120390 RVA: 0x00A1BD21 File Offset: 0x00A19F21
		public int BackgroundImageClusterTop { get; set; }

		// Token: 0x17009786 RID: 38790
		// (get) Token: 0x0601D647 RID: 120391 RVA: 0x00A1BD2A File Offset: 0x00A19F2A
		// (set) Token: 0x0601D648 RID: 120392 RVA: 0x00A1BD32 File Offset: 0x00A19F32
		[ClientCallableProperty]
		public bool BackgroundImageRendersAsIcon { get; set; }

		// Token: 0x17009787 RID: 38791
		// (get) Token: 0x0601D649 RID: 120393 RVA: 0x00A1BD3B File Offset: 0x00A19F3B
		// (set) Token: 0x0601D64A RID: 120394 RVA: 0x00A1BD43 File Offset: 0x00A19F43
		[ClientCallableProperty]
		public bool IsWide { get; set; }

		// Token: 0x17009788 RID: 38792
		// (get) Token: 0x0601D64B RID: 120395 RVA: 0x00A1BD4C File Offset: 0x00A19F4C
		// (set) Token: 0x0601D64C RID: 120396 RVA: 0x00A1BD54 File Offset: 0x00A19F54
		[ClientCallableProperty]
		public bool HoverDisabled { get; set; }

		// Token: 0x17009789 RID: 38793
		// (get) Token: 0x0601D64D RID: 120397 RVA: 0x00A1BD5D File Offset: 0x00A19F5D
		// (set) Token: 0x0601D64E RID: 120398 RVA: 0x00A1BD65 File Offset: 0x00A19F65
		[ClientCallableProperty]
		public bool TransparentOverlay { get; set; }

		// Token: 0x1700978A RID: 38794
		// (get) Token: 0x0601D64F RID: 120399 RVA: 0x00A1BD6E File Offset: 0x00A19F6E
		// (set) Token: 0x0601D650 RID: 120400 RVA: 0x00A1BD76 File Offset: 0x00A19F76
		public Guid VisibilityFeatureID { get; set; }

		// Token: 0x0601D651 RID: 120401 RVA: 0x00A1BD7F File Offset: 0x00A19F7F
		public TileData()
		{
			this.customFieldList = new List<KeyValuePair<string, string>>();
		}

		// Token: 0x0601D652 RID: 120402 RVA: 0x00A1BD92 File Offset: 0x00A19F92
		public void AddCustomField(string fieldName, string fieldValue)
		{
			this.customFieldList.Add(new KeyValuePair<string, string>(fieldName, fieldValue));
		}

		// Token: 0x0601D653 RID: 120403 RVA: 0x00A1BDA8 File Offset: 0x00A19FA8
		internal void WriteTo(StringBuilder jsonBuilder)
		{
			jsonBuilder.Append("{");
			this.WriteIntValue(jsonBuilder, "ID", this.ID);
			this.WriteStringValue(jsonBuilder, "Title", SPHttpUtility.HtmlEncode(this.Title));
			this.WriteStringValue(jsonBuilder, "BackgroundImageLocation", this.BackgroundImageLocation);
			if (this.BackgroundCollageImageLocations != null)
			{
				this.TryWriteEnumerable<string>(jsonBuilder, "BackgroundCollageImageLocations", this.BackgroundCollageImageLocations);
			}
			this.WriteStringValueIf(!string.IsNullOrEmpty(this.BodyText), jsonBuilder, "BodyText", this.BodyText);
			this.WriteStringValue(jsonBuilder, "Description", SPHttpUtility.HtmlEncode(this.Description));
			this.WriteStringValue(jsonBuilder, "LinkLocation", this.LinkLocation);
			this.WriteIntArray(jsonBuilder, "LaunchBehavior", new int[] { (int)this.LaunchBehavior });
			this.WriteIntValue(jsonBuilder, "TileOrder", this.TileOrder);
			if (this.BackgroundImageClusterLeft >= 0 && this.BackgroundImageClusterTop >= 0)
			{
				this.WriteIntValue(jsonBuilder, "BackgroundImageClusterX", this.BackgroundImageClusterLeft);
				this.WriteIntValue(jsonBuilder, "BackgroundImageClusterY", this.BackgroundImageClusterTop);
			}
			this.WriteIntValueIf(this.BackgroundImageRendersAsIcon, jsonBuilder, "BackgroundImageRendersAsIcon", 1);
			this.WriteIntValueIf(this.IsWide, jsonBuilder, "IsWide", 1);
			this.WriteIntValueIf(this.HoverDisabled, jsonBuilder, "HoverDisabled", 1);
			this.WriteIntValueIf(this.TransparentOverlay, jsonBuilder, "TransparentOverlay", 1);
			foreach (KeyValuePair<string, string> keyValuePair in this.customFieldList)
			{
				this.WriteStringValue(jsonBuilder, keyValuePair.Key, keyValuePair.Value);
			}
			jsonBuilder.Append("}");
		}

		// Token: 0x0601D654 RID: 120404 RVA: 0x00A1BF6C File Offset: 0x00A1A16C
		private void WriteIntValueIf(bool condition, StringBuilder jsonBuilder, string name, int value)
		{
			if (condition)
			{
				this.WriteIntValue(jsonBuilder, name, value);
			}
		}

		// Token: 0x0601D655 RID: 120405 RVA: 0x00A1BF7B File Offset: 0x00A1A17B
		private void WriteIntValue(StringBuilder jsonBuilder, string name, int value)
		{
			jsonBuilder.Append("\"");
			jsonBuilder.Append(name);
			jsonBuilder.Append("\":\"");
			jsonBuilder.Append(value);
			jsonBuilder.Append("\",");
		}

		// Token: 0x0601D656 RID: 120406 RVA: 0x00A1BFB1 File Offset: 0x00A1A1B1
		private void WriteStringValueIf(bool condition, StringBuilder jsonBuilder, string name, string value)
		{
			if (condition)
			{
				this.WriteStringValue(jsonBuilder, name, value);
			}
		}

		// Token: 0x0601D657 RID: 120407 RVA: 0x00A1BFC0 File Offset: 0x00A1A1C0
		private void WriteStringValue(StringBuilder jsonBuilder, string name, string value)
		{
			jsonBuilder.Append("\"");
			jsonBuilder.Append(name);
			jsonBuilder.Append("\":\"");
			if (!string.IsNullOrEmpty(value))
			{
				jsonBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(value));
			}
			jsonBuilder.Append("\",");
		}

		// Token: 0x0601D658 RID: 120408 RVA: 0x00A1C010 File Offset: 0x00A1A210
		private void TryWriteEnumerable<T>(StringBuilder jsonBuilder, string name, IEnumerable<T> enumerable)
		{
			IEnumerator<T> enumerator = enumerable.GetEnumerator();
			bool flag = true;
			if (enumerator.MoveNext())
			{
				jsonBuilder.Append("\"");
				jsonBuilder.Append(name);
				jsonBuilder.Append("\": [");
				do
				{
					if (!flag)
					{
						jsonBuilder.Append(",");
					}
					else
					{
						flag = false;
					}
					jsonBuilder.Append("\"");
					T t = enumerator.Current;
					jsonBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(t.ToString()));
					jsonBuilder.Append("\"");
				}
				while (enumerator.MoveNext());
				jsonBuilder.Append("],");
			}
		}

		// Token: 0x0601D659 RID: 120409 RVA: 0x00A1C0B0 File Offset: 0x00A1A2B0
		private void WriteIntArray(StringBuilder jsonBuilder, string name, int[] values)
		{
			jsonBuilder.Append("\"");
			jsonBuilder.Append(name);
			jsonBuilder.Append("\": [");
			if (values != null)
			{
				for (int i = 0; i < values.Length; i++)
				{
					if (i > 0)
					{
						jsonBuilder.Append(",");
					}
					jsonBuilder.Append("\"");
					jsonBuilder.Append(values[i]);
					jsonBuilder.Append("\"");
				}
			}
			jsonBuilder.Append("],");
		}

		// Token: 0x04018A17 RID: 100887
		private IList<KeyValuePair<string, string>> customFieldList;
	}
}
