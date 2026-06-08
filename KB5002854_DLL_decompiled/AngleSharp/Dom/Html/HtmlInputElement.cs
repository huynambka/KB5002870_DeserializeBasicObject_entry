using System;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Dom.Io;
using AngleSharp.Extensions;
using AngleSharp.Html;
using AngleSharp.Html.InputTypes;
using AngleSharp.Services;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlInputElement : HtmlTextFormControlElement, IHtmlInputElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers, IValidation
{
	private BaseInputType _type;

	private bool? _checked;

	public override string DefaultValue
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Value) ?? string.Empty;
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Value, value);
		}
	}

	public bool IsDefaultChecked
	{
		get
		{
			return this.HasOwnAttribute(AttributeNames.Checked);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Checked, value ? string.Empty : null);
		}
	}

	public bool IsChecked
	{
		get
		{
			if (!_checked.HasValue)
			{
				return IsDefaultChecked;
			}
			return _checked.Value;
		}
		set
		{
			_checked = value;
		}
	}

	public string Type
	{
		get
		{
			return _type.Name;
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Type, value);
		}
	}

	public bool IsIndeterminate { get; set; }

	public bool IsMultiple
	{
		get
		{
			return this.HasOwnAttribute(AttributeNames.Multiple);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Multiple, value ? string.Empty : null);
		}
	}

	public DateTime? ValueAsDate
	{
		get
		{
			return _type.ConvertToDate(base.Value);
		}
		set
		{
			if (!value.HasValue)
			{
				base.Value = string.Empty;
			}
			else
			{
				base.Value = _type.ConvertFromDate(value.Value);
			}
		}
	}

	public double ValueAsNumber
	{
		get
		{
			return _type.ConvertToNumber(base.Value) ?? double.NaN;
		}
		set
		{
			if (double.IsInfinity(value))
			{
				throw new DomException(DomError.TypeMismatch);
			}
			if (double.IsNaN(value))
			{
				base.Value = string.Empty;
			}
			else
			{
				base.Value = _type.ConvertFromNumber(value);
			}
		}
	}

	public string FormAction
	{
		get
		{
			if (base.Form == null)
			{
				return string.Empty;
			}
			return base.Form.Action;
		}
		set
		{
			if (base.Form != null)
			{
				base.Form.Action = value;
			}
		}
	}

	public string FormEncType
	{
		get
		{
			if (base.Form == null)
			{
				return string.Empty;
			}
			return base.Form.Enctype;
		}
		set
		{
			if (base.Form != null)
			{
				base.Form.Enctype = value;
			}
		}
	}

	public string FormMethod
	{
		get
		{
			if (base.Form == null)
			{
				return string.Empty;
			}
			return base.Form.Method;
		}
		set
		{
			if (base.Form != null)
			{
				base.Form.Method = value;
			}
		}
	}

	public bool FormNoValidate
	{
		get
		{
			if (base.Form == null)
			{
				return false;
			}
			return base.Form.NoValidate;
		}
		set
		{
			if (base.Form != null)
			{
				base.Form.NoValidate = value;
			}
		}
	}

	public string FormTarget
	{
		get
		{
			if (base.Form == null)
			{
				return string.Empty;
			}
			return base.Form.Target;
		}
		set
		{
			if (base.Form != null)
			{
				base.Form.Target = value;
			}
		}
	}

	public string Accept
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Accept);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Accept, value);
		}
	}

	public Alignment Align
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Align).ToEnum(Alignment.Left);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Align, value.ToString());
		}
	}

	public string AlternativeText
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Alt);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Alt, value);
		}
	}

	public string Autocomplete
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.AutoComplete);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.AutoComplete, value);
		}
	}

	public IFileList Files
	{
		get
		{
			if (_type is FileInputType fileInputType)
			{
				return fileInputType.Files;
			}
			return null;
		}
	}

	public IHtmlDataListElement List
	{
		get
		{
			Document owner = base.Owner;
			if (owner != null)
			{
				string ownAttribute = this.GetOwnAttribute(AttributeNames.List);
				return owner.GetElementById(ownAttribute) as IHtmlDataListElement;
			}
			return null;
		}
	}

	public string Maximum
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Max);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Max, value);
		}
	}

	public string Minimum
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Min);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Min, value);
		}
	}

	public string Pattern
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Pattern);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Pattern, value);
		}
	}

	public int Size
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Size).ToInteger(20);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Size, value.ToString());
		}
	}

	public string Source
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Src);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Src, value);
		}
	}

	public string Step
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Step);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Step, value);
		}
	}

	public string UseMap
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.UseMap);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.UseMap, value);
		}
	}

	public int DisplayWidth
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Width).ToInteger(OriginalWidth);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Width, value.ToString());
		}
	}

	public int DisplayHeight
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Height).ToInteger(OriginalHeight);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Height, value.ToString());
		}
	}

	public int OriginalWidth
	{
		get
		{
			if (_type is ImageInputType imageInputType)
			{
				return imageInputType.Width;
			}
			return 0;
		}
	}

	public int OriginalHeight
	{
		get
		{
			if (_type is ImageInputType imageInputType)
			{
				return imageInputType.Height;
			}
			return 0;
		}
	}

	internal bool IsVisited { get; set; }

	internal bool IsActive { get; set; }

	internal bool IsMutable
	{
		get
		{
			if (!base.IsDisabled)
			{
				return !base.IsReadOnly;
			}
			return false;
		}
	}

	static HtmlInputElement()
	{
		Element.RegisterCallback(AttributeNames.Type, delegate(HtmlInputElement element, string value)
		{
			element.UpdateType(value);
		});
	}

	public HtmlInputElement(Document owner, string prefix = null)
		: base(owner, TagNames.Input, prefix, NodeFlags.SelfClosing)
	{
	}

	public override void DoClick()
	{
		if (!IsClickedCancelled())
		{
			string type = Type;
			IHtmlFormElement form = base.Form;
			if (type.Is(InputTypeNames.Submit) && form != null)
			{
				form.SubmitAsync();
			}
			else if (type.Is(InputTypeNames.Reset))
			{
				form?.Reset();
			}
		}
	}

	public sealed override INode Clone(bool deep = true)
	{
		HtmlInputElement obj = (HtmlInputElement)base.Clone(deep);
		obj._checked = _checked;
		obj.UpdateType(_type.Name);
		return obj;
	}

	internal override FormControlState SaveControlState()
	{
		return new FormControlState(base.Name, Type, base.Value);
	}

	internal override void RestoreFormControlState(FormControlState state)
	{
		if (state.Type.Is(Type) && state.Name.Is(base.Name))
		{
			base.Value = state.Value;
		}
	}

	public void StepUp(int n = 1)
	{
		_type.DoStep(n);
	}

	public void StepDown(int n = 1)
	{
		_type.DoStep(-n);
	}

	internal override void SetupElement()
	{
		base.SetupElement();
		string ownAttribute = this.GetOwnAttribute(AttributeNames.Type);
		UpdateType(ownAttribute);
	}

	private void UpdateType(string type)
	{
		IInputTypeFactory factory = base.Owner.Options.GetFactory<IInputTypeFactory>();
		_type = factory.Create(this, type);
	}

	internal override void ConstructDataSet(FormDataSet dataSet, IHtmlElement submitter)
	{
		if (_type.IsAppendingData(submitter))
		{
			_type.ConstructDataSet(dataSet);
		}
	}

	internal override void Reset()
	{
		base.Reset();
		_checked = null;
		UpdateType(Type);
	}

	protected override void Check(ValidityState state)
	{
		base.Check(state);
		_type.Check(state);
	}

	protected override bool CanBeValidated()
	{
		if (_type.CanBeValidated)
		{
			return base.CanBeValidated();
		}
		return false;
	}
}
