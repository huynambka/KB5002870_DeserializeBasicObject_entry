using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "personOrGroupColumn", RequiredRight = ResourceRight.None, ServerTypeId = "58ae230f-d647-4bb5-8a90-d3bbc88a27bd", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class PersonOrGroupColumnFacet : BaseColumnFacet
{
	private bool? m_allowMultipleSelection;

	[ClientCallableProperty(Name = "allowMultipleSelection", RequiredRight = ResourceRight.None)]
	public bool AllowMultipleSelection
	{
		get
		{
			return m_allowMultipleSelection == true;
		}
		set
		{
			m_allowMultipleSelection = value;
		}
	}

	[ClientCallableProperty(Name = "displayAs", RequiredRight = ResourceRight.None)]
	public string DisplayAs { get; set; }

	[ClientCallableProperty(Name = "format", RequiredRight = ResourceRight.None)]
	public string Format { get; set; }

	internal override SPFieldType Type => (SPFieldType)20;

	public PersonOrGroupColumnFacet()
	{
	}

	public PersonOrGroupColumnFacet(ISPFieldUserWrapper field)
	{
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Expected I4, but got Unknown
		AllowMultipleSelection = field.AllowMultipleValues;
		switch (field.LookupFieldName)
		{
		case "Name":
			DisplayAs = "account";
			break;
		case "ContentTypeDisp":
			DisplayAs = "contentType";
			break;
		case "Created":
			DisplayAs = "created";
			break;
		case "Department":
			DisplayAs = "department";
			break;
		case "FirstName":
			DisplayAs = "firstName";
			break;
		case "ID":
			DisplayAs = "id";
			break;
		case "LastName":
			DisplayAs = "lastName";
			break;
		case "MobilePhone":
			DisplayAs = "mobilePhone";
			break;
		case "Modified":
			DisplayAs = "modified";
			break;
		case "Title":
			DisplayAs = "name";
			break;
		case "NameWithPictureAndDetails":
			DisplayAs = "nameWithPictureAndDetails";
			break;
		default:
			DisplayAs = "nameWithPresence";
			break;
		case "Office":
			DisplayAs = "office";
			break;
		case "PictureOnly_Size_36px":
			DisplayAs = "pictureOnly36x36";
			break;
		case "PictureOnly_Size_48px":
			DisplayAs = "pictureOnly48x48";
			break;
		case "PictureOnly_Size_72px":
			DisplayAs = "pictureOnly72x72";
			break;
		case "SipAddress":
			DisplayAs = "sipAddress";
			break;
		case "JobTitle":
			DisplayAs = "title";
			break;
		case "UserName":
			DisplayAs = "userName";
			break;
		case "EMail":
			DisplayAs = "workEmail";
			break;
		case "WorkPhone":
			DisplayAs = "workPhone";
			break;
		}
		SPFieldUserSelectionMode selectionMode = field.SelectionMode;
		switch ((int)selectionMode)
		{
		case 1:
			Format = "peopleAndGroups";
			break;
		case 0:
			Format = "peopleOnly";
			break;
		}
	}

	internal override void ApplyTo(ISPFieldWrapper field)
	{
		if (!(field is ISPFieldUserWrapper iSPFieldUserWrapper))
		{
			return;
		}
		if (m_allowMultipleSelection.HasValue)
		{
			iSPFieldUserWrapper.AllowMultipleValues = m_allowMultipleSelection == true;
		}
		if (DisplayAs != null)
		{
			switch (DisplayAs)
			{
			case "account":
				iSPFieldUserWrapper.LookupFieldName = "Name";
				break;
			case "contentType":
				iSPFieldUserWrapper.LookupFieldName = "ContentTypeDisp";
				break;
			case "created":
				iSPFieldUserWrapper.LookupFieldName = "Created";
				break;
			case "department":
				iSPFieldUserWrapper.LookupFieldName = "Department";
				break;
			case "firstName":
				iSPFieldUserWrapper.LookupFieldName = "FirstName";
				break;
			case "id":
				iSPFieldUserWrapper.LookupFieldName = "ID";
				break;
			case "lastName":
				iSPFieldUserWrapper.LookupFieldName = "LastName";
				break;
			case "mobilePhone":
				iSPFieldUserWrapper.LookupFieldName = "MobilePhone";
				break;
			case "modified":
				iSPFieldUserWrapper.LookupFieldName = "Modified";
				break;
			case "name":
				iSPFieldUserWrapper.LookupFieldName = "Title";
				break;
			case "nameWithPictureAndDetails":
				iSPFieldUserWrapper.LookupFieldName = "NameWithPictureAndDetails";
				break;
			case "nameWithPresence":
				iSPFieldUserWrapper.LookupFieldName = "ImnName";
				break;
			case "office":
				iSPFieldUserWrapper.LookupFieldName = "Office";
				break;
			case "pictureOnly36x36":
				iSPFieldUserWrapper.LookupFieldName = "PictureOnly_Size_36px";
				break;
			case "pictureOnly48x48":
				iSPFieldUserWrapper.LookupFieldName = "PictureOnly_Size_48px";
				break;
			case "pictureOnly72x72":
				iSPFieldUserWrapper.LookupFieldName = "PictureOnly_Size_72px";
				break;
			case "sipAddress":
				iSPFieldUserWrapper.LookupFieldName = "SipAddress";
				break;
			case "title":
				iSPFieldUserWrapper.LookupFieldName = "JobTitle";
				break;
			case "userName":
				iSPFieldUserWrapper.LookupFieldName = "UserName";
				break;
			case "workEmail":
				iSPFieldUserWrapper.LookupFieldName = "EMail";
				break;
			case "workPhone":
				iSPFieldUserWrapper.LookupFieldName = "WorkPhone";
				break;
			}
		}
		if (Format != null)
		{
			switch (Format)
			{
			case "peopleAndGroups":
				iSPFieldUserWrapper.SelectionMode = (SPFieldUserSelectionMode)1;
				break;
			case "peopleOnly":
				iSPFieldUserWrapper.SelectionMode = (SPFieldUserSelectionMode)0;
				break;
			}
		}
	}
}
