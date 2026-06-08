using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "choiceColumn", RequiredRight = ResourceRight.None, ServerTypeId = "d3b67ac0-e5da-487b-b6de-ecfc495e8bff", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class ChoiceColumnFacet : BaseColumnFacet
{
	private bool? m_allowTextEntry;

	[ClientCallableProperty(Name = "allowTextEntry", RequiredRight = ResourceRight.None)]
	public bool AllowTextEntry
	{
		get
		{
			return m_allowTextEntry == true;
		}
		set
		{
			m_allowTextEntry = value;
		}
	}

	[ClientCallableProperty(Name = "choices", RequiredRight = ResourceRight.None)]
	public string[] Choices { get; set; }

	[ClientCallableProperty(Name = "displayAs", RequiredRight = ResourceRight.None)]
	public string DisplayAs { get; set; }

	internal override SPFieldType Type
	{
		get
		{
			if (!(DisplayAs == "checkBoxes"))
			{
				return (SPFieldType)6;
			}
			return (SPFieldType)15;
		}
	}

	public ChoiceColumnFacet()
	{
	}

	public ChoiceColumnFacet(ISPFieldChoiceWrapper field)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected I4, but got Unknown
		AllowTextEntry = field.FillInChoice;
		Choices = field.Choices;
		SPChoiceFormatType editFormat = field.EditFormat;
		switch ((int)editFormat)
		{
		case 0:
			DisplayAs = "dropDownMenu";
			break;
		case 1:
			DisplayAs = "radioButtons";
			break;
		}
	}

	public ChoiceColumnFacet(ISPFieldMultiChoiceWrapper field)
	{
		AllowTextEntry = field.FillInChoice;
		Choices = field.Choices;
		DisplayAs = "checkBoxes";
	}

	internal override void ApplyTo(ISPFieldWrapper field)
	{
		if (!(field is ISPFieldMultiChoiceWrapper iSPFieldMultiChoiceWrapper))
		{
			return;
		}
		if (m_allowTextEntry.HasValue)
		{
			iSPFieldMultiChoiceWrapper.FillInChoice = m_allowTextEntry == true;
		}
		if (Choices != null)
		{
			iSPFieldMultiChoiceWrapper.Choices = Choices;
		}
		if (field is ISPFieldChoiceWrapper iSPFieldChoiceWrapper && DisplayAs != null)
		{
			switch (DisplayAs)
			{
			case "dropDownMenu":
				iSPFieldChoiceWrapper.EditFormat = (SPChoiceFormatType)0;
				break;
			case "radioButtons":
				iSPFieldChoiceWrapper.EditFormat = (SPChoiceFormatType)1;
				break;
			}
		}
	}
}
