using System;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class SlicerEntityEditor : FilterPropertyEditorControl<BusinessDataFilterWebPart>
{
	private sealed class InternalEditor : BdcEntityEditorBase<BusinessDataFilterWebPart>
	{
		protected override void ApplyChanges(BusinessDataFilterWebPart webPart)
		{
			if (base.SelectedEntity != null)
			{
				webPart.BdcEntityName = ((IMetadataStruct)base.SelectedEntity).Name;
				webPart.SystemInstanceName = ((IMetadataStruct)base.SelectedSystemInstance).Name;
				webPart.BdcEntityNamespace = ((IDataClass)base.SelectedEntity).Namespace;
			}
			else
			{
				string text = (webPart.SystemInstanceName = string.Empty);
				string bdcEntityNamespace = (webPart.BdcEntityName = text);
				webPart.BdcEntityNamespace = bdcEntityNamespace;
			}
		}

		protected override void SyncChanges(BusinessDataFilterWebPart webPart)
		{
			SyncChanges(webPart.SystemInstanceName, webPart.BdcEntityName, webPart.BdcEntityNamespace);
		}
	}

	public new BdcEntityEditorBase<BusinessDataFilterWebPart> Editor => (InternalEditor)base.Editor;

	public IEntity SelectedEntity => Editor.SelectedEntity;

	public event EventHandler EntityChanged
	{
		add
		{
			Editor.EntityChanged += value;
		}
		remove
		{
			Editor.EntityChanged -= value;
		}
	}

	public SlicerEntityEditor()
		: base(WCUtil.Text(htmlEncode: false, (LocStringId)2194), (ComposedPropertyEditor<BusinessDataFilterWebPart>)new InternalEditor())
	{
		base.DisableWhenConnected = true;
	}
}
