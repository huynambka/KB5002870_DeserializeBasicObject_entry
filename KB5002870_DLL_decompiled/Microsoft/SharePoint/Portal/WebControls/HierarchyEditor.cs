using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class HierarchyEditor : FilterPropertyEditorControl<ScorecardFilterWebPart>
{
	private sealed class InternalEditor : StringSelectPropertyEditor<ScorecardFilterWebPart>
	{
		private OdcFileNameEditor odcFileEditor;

		private DimensionEditor dimensionEditor;

		private Hierarchy selectedHierarchy;

		public Hierarchy SelectedHierarchy
		{
			get
			{
				if (selectedHierarchy == (Hierarchy)null)
				{
					Dimension selectedDimension = dimensionEditor.SelectedDimension;
					if (selectedDimension != (Dimension)null)
					{
						string value = Value;
						if (!string.IsNullOrEmpty(value))
						{
							selectedHierarchy = selectedDimension.Hierarchies.Find(value);
						}
					}
				}
				return selectedHierarchy;
			}
		}

		public InternalEditor(OdcFileNameEditor odcFileEditor, DimensionEditor dimensionEditor)
			: base("AS_hierarchy", required: true)
		{
			this.odcFileEditor = odcFileEditor;
			this.dimensionEditor = dimensionEditor;
			DimensionEditor obj = this.dimensionEditor;
			EventHandler value = delegate
			{
				Repopulate();
			};
			obj.DimensionChanged += value;
		}

		protected override void ApplyChanges(ScorecardFilterWebPart webPart)
		{
			if (SelectedHierarchy != (Hierarchy)null)
			{
				webPart.HierarchyName = SelectedHierarchy.Name;
			}
			EnsureConnectedToScorecard();
		}

		protected override void SyncChanges(ScorecardFilterWebPart webPart)
		{
			Value = webPart.HierarchyName;
		}

		protected override void AddListItems()
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			Dimension selectedDimension = dimensionEditor.SelectedDimension;
			if (!(selectedDimension != (Dimension)null))
			{
				return;
			}
			ListItemCollection items = base.List.Items;
			items.Add(new ListItem());
			string text = selectedDimension.Caption + ".";
			Enumerator enumerator = selectedDimension.Hierarchies.GetEnumerator();
			while (((Enumerator)(ref enumerator)).MoveNext())
			{
				Hierarchy current = ((Enumerator)(ref enumerator)).Current;
				string text2 = current.Caption;
				if (text2.StartsWith(text, StringComparison.Ordinal))
				{
					text2 = text2.Substring(text.Length);
				}
				items.Add(new ListItem(text2, current.Name));
			}
		}

		protected override DropDownList CreateEditControl()
		{
			DropDownList dropDownList = base.CreateEditControl();
			dropDownList.SelectedIndexChanged += delegate
			{
				selectedHierarchy = null;
			};
			return dropDownList;
		}

		private void EnsureConnectedToScorecard()
		{
			KPIListWebPart selectedScorecard = odcFileEditor.SelectedScorecard;
			if (selectedScorecard == null)
			{
				return;
			}
			WebPartManager webPartManager = base.Host.WebPartManager;
			bool flag = false;
			foreach (WebPartConnection connection in webPartManager.Connections)
			{
				if ((object)connection.Consumer == selectedScorecard && (object)connection.Provider == base.Host.AssociatedWebPart)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				return;
			}
			ProviderConnectionPoint providerConnectionPoint = null;
			foreach (ProviderConnectionPoint providerConnectionPoint2 in webPartManager.GetProviderConnectionPoints((WebPart)(object)base.Host.AssociatedWebPart))
			{
				if (providerConnectionPoint2.InterfaceType == typeof(IScorecardFilterValues))
				{
					providerConnectionPoint = providerConnectionPoint2;
					break;
				}
			}
			if (providerConnectionPoint == null)
			{
				ULS.SendTraceTag(947483187u, ULSCat.msoulscat_scorecardfiltertoolpart_cs, ULSTraceLevel.Medium, "Could not get IScorecardFilterValues provider connection point from Scorecard filter {0} on page {1}", ((Control)(object)base.Host.AssociatedWebPart).ID, SPAlternateUrl.ContextUri.ToString());
			}
			ConsumerConnectionPoint consumerConnectionPoint = null;
			foreach (ConsumerConnectionPoint consumerConnectionPoint2 in webPartManager.GetConsumerConnectionPoints((WebPart)(object)selectedScorecard))
			{
				if (consumerConnectionPoint2.InterfaceType == typeof(IScorecardFilterValues))
				{
					consumerConnectionPoint = consumerConnectionPoint2;
					break;
				}
			}
			if (consumerConnectionPoint == null)
			{
				ULS.SendTraceTag(947483188u, ULSCat.msoulscat_scorecardfiltertoolpart_cs, ULSTraceLevel.Medium, "Could not get IScorecardFilterValues consumer connection point from Scorecard Web Part {0} on page {1}", ((Control)(object)selectedScorecard).ID, SPAlternateUrl.ContextUri.ToString());
			}
			if (providerConnectionPoint != null && consumerConnectionPoint != null)
			{
				webPartManager.ConnectWebParts((WebPart)(object)base.Host.AssociatedWebPart, providerConnectionPoint, (WebPart)(object)selectedScorecard, consumerConnectionPoint);
			}
		}
	}

	public Hierarchy SelectedHierarchy => ((InternalEditor)base.Editor).SelectedHierarchy;

	public HierarchyEditor(OdcFileNameEditor odcFileEditor, DimensionEditor dimensionEditor)
		: base(WCUtil.Text(htmlEncode: false, (LocStringId)2177), (ComposedPropertyEditor<ScorecardFilterWebPart>)new InternalEditor(odcFileEditor, dimensionEditor))
	{
		base.DisableWhenConnected = true;
	}
}
