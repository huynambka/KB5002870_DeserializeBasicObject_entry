using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "textColumn", RequiredRight = ResourceRight.None, ServerTypeId = "a3328bbb-dbf2-4780-9fbb-3e7d11b41348", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class TextColumnFacet : BaseColumnFacet
{
	private bool? m_allowMultipleLines;

	private bool? m_appendChangesToExistingText;

	private int? m_linesForEditing;

	private int? m_maxLength;

	[ClientCallableProperty(Name = "allowMultipleLines", RequiredRight = ResourceRight.None)]
	public bool AllowMultipleLines
	{
		get
		{
			return m_allowMultipleLines == true;
		}
		set
		{
			m_allowMultipleLines = value;
		}
	}

	[ClientCallableProperty(Name = "appendChangesToExistingText", RequiredRight = ResourceRight.None)]
	public bool AppendChangesToExistingText
	{
		get
		{
			return m_appendChangesToExistingText == true;
		}
		set
		{
			m_appendChangesToExistingText = value;
		}
	}

	[ClientCallableProperty(Name = "linesForEditing", RequiredRight = ResourceRight.None)]
	public int LinesForEditing
	{
		get
		{
			return m_linesForEditing.GetValueOrDefault();
		}
		set
		{
			m_linesForEditing = value;
		}
	}

	[ClientCallableProperty(Name = "maxLength", RequiredRight = ResourceRight.None)]
	public int MaxLength
	{
		get
		{
			return m_maxLength.GetValueOrDefault();
		}
		set
		{
			m_maxLength = value;
		}
	}

	[ClientCallableProperty(Name = "textType", RequiredRight = ResourceRight.None)]
	public string TextType { get; set; }

	internal override SPFieldType Type
	{
		get
		{
			if (!AllowMultipleLines)
			{
				return (SPFieldType)2;
			}
			return (SPFieldType)3;
		}
	}

	public TextColumnFacet()
	{
	}

	public TextColumnFacet(ISPFieldMultiLineTextWrapper field)
	{
		AllowMultipleLines = true;
		AppendChangesToExistingText = field.AppendOnly;
		LinesForEditing = field.NumberOfLines;
		TextType = (field.RichText ? "richText" : "plain");
	}

	public TextColumnFacet(ISPFieldTextWrapper field)
	{
		MaxLength = field.MaxLength;
	}

	internal override void ApplyTo(ISPFieldWrapper field)
	{
		if (field is ISPFieldTextWrapper iSPFieldTextWrapper)
		{
			if (m_maxLength.HasValue)
			{
				iSPFieldTextWrapper.MaxLength = m_maxLength.GetValueOrDefault();
			}
		}
		else
		{
			if (!(field is ISPFieldMultiLineTextWrapper iSPFieldMultiLineTextWrapper))
			{
				return;
			}
			if (m_appendChangesToExistingText.HasValue)
			{
				iSPFieldMultiLineTextWrapper.AppendOnly = m_appendChangesToExistingText == true;
			}
			if (m_linesForEditing.HasValue)
			{
				iSPFieldMultiLineTextWrapper.NumberOfLines = m_linesForEditing.GetValueOrDefault();
			}
			if (TextType != null)
			{
				switch (TextType)
				{
				case "plain":
					iSPFieldMultiLineTextWrapper.RichText = false;
					break;
				case "richText":
					iSPFieldMultiLineTextWrapper.RichText = true;
					break;
				}
			}
		}
	}
}
