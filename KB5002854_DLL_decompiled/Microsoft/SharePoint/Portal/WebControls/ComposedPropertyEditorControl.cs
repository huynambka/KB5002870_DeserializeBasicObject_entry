using System;
using System.Collections.ObjectModel;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Resources;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class ComposedPropertyEditorControl<WPType> : CustomPropertyEditorControl<WPType>, IComposedPropertyEditorHost<WPType> where WPType : WebPart
{
	private IComposedPropertyEditor<WPType>[] editors;

	protected IComposedPropertyEditor<WPType> Editor
	{
		get
		{
			if (editors == null)
			{
				return null;
			}
			if (editors.Length != 1)
			{
				throw new InvalidOperationException("There are multiple editors. Use the 'Editors' property instead.");
			}
			return editors[0];
		}
	}

	protected ReadOnlyCollection<IComposedPropertyEditor<WPType>> Editors
	{
		get
		{
			if (editors != null)
			{
				return new ReadOnlyCollection<IComposedPropertyEditor<WPType>>(editors);
			}
			return null;
		}
	}

	WPType IComposedPropertyEditorHost<WPType>.AssociatedWebPart => base.AssociatedWebPart;

	string IComposedPropertyEditorHost<WPType>.ClientID => ClientID;

	ControlCollection IComposedPropertyEditorHost<WPType>.Controls => Controls;

	Page IComposedPropertyEditorHost<WPType>.Page => Page;

	StateBag IComposedPropertyEditorHost<WPType>.ViewState => ViewState;

	WebPartManager IComposedPropertyEditorHost<WPType>.WebPartManager => base.WebPartManager;

	public ComposedPropertyEditorControl()
	{
	}

	public ComposedPropertyEditorControl(LocStringId titleId)
		: base(titleId)
	{
	}

	public ComposedPropertyEditorControl(params IComposedPropertyEditor<WPType>[] editors)
	{
		SetEditors(editors);
	}

	public ComposedPropertyEditorControl(LocStringId titleId, params IComposedPropertyEditor<WPType>[] editors)
		: base(titleId)
	{
		SetEditors(editors);
	}

	public ComposedPropertyEditorControl(string title)
		: base(title)
	{
	}

	public ComposedPropertyEditorControl(string title, params IComposedPropertyEditor<WPType>[] editors)
		: base(title)
	{
		SetEditors(editors);
	}

	private void SetEditors(IComposedPropertyEditor<WPType>[] editors)
	{
		if (editors == null || editors.Length == 0)
		{
			return;
		}
		foreach (IComposedPropertyEditor<WPType> composedPropertyEditor in editors)
		{
			if (composedPropertyEditor == null)
			{
				throw new ArgumentNullException("editors", "One of the editors was null.");
			}
		}
		this.editors = editors;
		foreach (IComposedPropertyEditor<WPType> composedPropertyEditor2 in editors)
		{
			composedPropertyEditor2.SetHost(this);
		}
	}

	public override void ApplyChanges()
	{
		if (editors != null)
		{
			IComposedPropertyEditor<WPType>[] array = editors;
			foreach (IComposedPropertyEditor<WPType> composedPropertyEditor in array)
			{
				composedPropertyEditor.ApplyChanges(base.AssociatedWebPart);
			}
		}
	}

	public override void SyncChanges()
	{
		if (editors != null)
		{
			IComposedPropertyEditor<WPType>[] array = editors;
			foreach (IComposedPropertyEditor<WPType> composedPropertyEditor in array)
			{
				composedPropertyEditor.SyncChanges(base.AssociatedWebPart);
			}
		}
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (editors != null)
		{
			IComposedPropertyEditor<WPType>[] array = editors;
			foreach (IComposedPropertyEditor<WPType> composedPropertyEditor in array)
			{
				composedPropertyEditor.CreateChildControls();
			}
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (editors != null)
		{
			IComposedPropertyEditor<WPType>[] array = editors;
			foreach (IComposedPropertyEditor<WPType> composedPropertyEditor in array)
			{
				composedPropertyEditor.OnInit();
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (editors != null)
		{
			IComposedPropertyEditor<WPType>[] array = editors;
			foreach (IComposedPropertyEditor<WPType> composedPropertyEditor in array)
			{
				composedPropertyEditor.OnLoad();
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (editors != null)
		{
			IComposedPropertyEditor<WPType>[] array = editors;
			foreach (IComposedPropertyEditor<WPType> composedPropertyEditor in array)
			{
				composedPropertyEditor.OnPreRender();
			}
		}
	}

	CustomValidator IComposedPropertyEditorHost<WPType>.CreateCustomValidator()
	{
		return CustomPropertyEditorControlBase.CreateCustomValidator();
	}

	RequiredFieldValidator IComposedPropertyEditorHost<WPType>.CreateRequiredFieldValidator(Control controlToValidate)
	{
		return CustomPropertyEditorControlBase.CreateRequiredFieldValidator(controlToValidate);
	}

	Control IComposedPropertyEditorHost<WPType>.CreateRequiredValueMarkerLabel()
	{
		return CustomPropertyEditorControlBase.CreateRequiredValueMarkerLabel();
	}

	void IComposedPropertyEditorHost<WPType>.EnsureChildControls()
	{
		EnsureChildControls();
	}
}
