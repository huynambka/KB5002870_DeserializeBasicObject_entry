using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class ProjectCustomFieldControl
{
	private const string pfpGeneralPrefix = "pfp_";

	private const string pfpNamePrefix = "pfp_Name";

	private const string pfpDescriptionPrefix = "pfp_Description";

	private const string pfpControlPrefix = "pfp_Control";

	private const string pfpContainingElementPrefix = "pfp_ContainingElem";

	private const int guidIdLength = 32;

	private const int guidPlusSeperatorLength = 33;

	private static string[] ValidPrefixes = new string[4] { "pfp_Name", "pfp_Description", "pfp_Control", "pfp_ContainingElem" };

	private PlaceHolder nameControl;

	private PlaceHolder descriptionControl;

	private PlaceHolder valueControl;

	private List<Control> containingElements = new List<Control>();

	public PlaceHolder NamePlaceHolder => nameControl;

	public PlaceHolder DescriptionPlaceHolder => descriptionControl;

	public PlaceHolder ValuePlaceHolder => valueControl;

	internal static bool IsProjectFieldPartControl(Control webControl)
	{
		if (webControl != null && webControl.ID != null)
		{
			return webControl.ID.StartsWith("pfp_", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static string BuildFullId(Control webControl, Guid customFieldId)
	{
		if (webControl == null)
		{
			return null;
		}
		if (ParsePrefixInformation(webControl, out var prefixType, out var idEnding))
		{
			return prefixType + "_" + GuidToIDPart(customFieldId) + idEnding;
		}
		return webControl.ID;
	}

	internal static void AddControlToCollection(Dictionary<Guid, ProjectCustomFieldControl> collection, Control webControl)
	{
		if (ParseControlId(webControl, out var customFieldId, out var prefixType))
		{
			if (!collection.ContainsKey(customFieldId))
			{
				collection[customFieldId] = new ProjectCustomFieldControl();
			}
			collection[customFieldId].AddControl(prefixType, webControl);
		}
	}

	private static bool ParsePrefixInformation(Control webControl, out string prefixType, out string idEnding)
	{
		if (webControl.ID != null)
		{
			string[] validPrefixes = ValidPrefixes;
			foreach (string text in validPrefixes)
			{
				if (webControl.ID.StartsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					prefixType = text;
					idEnding = webControl.ID.Substring(text.Length);
					return true;
				}
			}
		}
		prefixType = null;
		idEnding = null;
		return false;
	}

	private static bool ParseControlId(Control webControl, out Guid customFieldId, out string prefixType)
	{
		customFieldId = Guid.Empty;
		prefixType = null;
		if (ParsePrefixInformation(webControl, out prefixType, out var idEnding) && !string.IsNullOrEmpty(idEnding) && idEnding.Length >= 33)
		{
			customFieldId = ParseGuidIDPart(idEnding.Substring(1, 32));
			return Guid.Empty != customFieldId;
		}
		return false;
	}

	private static string GuidToIDPart(Guid customFieldId)
	{
		return customFieldId.ToString().Replace("-", "");
	}

	private static Guid ParseGuidIDPart(string guidIdPart)
	{
		if (guidIdPart.Length != 32)
		{
			return Guid.Empty;
		}
		return new Guid($"{guidIdPart.Substring(0, 8)}-{guidIdPart.Substring(8, 4)}-{guidIdPart.Substring(12, 4)}-{guidIdPart.Substring(16, 4)}-{guidIdPart.Substring(20, 12)}");
	}

	public string[] ContainingElementIds()
	{
		List<string> list = new List<string>();
		foreach (Control containingElement in containingElements)
		{
			list.Add(containingElement.ClientID);
		}
		return list.ToArray();
	}

	public void AddControl(string prefixType, Control webControl)
	{
		switch (prefixType)
		{
		case "pfp_Name":
			nameControl = webControl as PlaceHolder;
			break;
		case "pfp_Description":
			descriptionControl = webControl as PlaceHolder;
			break;
		case "pfp_Control":
			valueControl = webControl as PlaceHolder;
			break;
		case "pfp_ContainingElem":
			containingElements.Add(webControl);
			break;
		}
	}
}
