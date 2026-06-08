using System.Text;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal sealed class AddInInfo
{
	private string addInName;

	private string officeApplicationName;

	public string AddInName => addInName;

	public string OfficeApplicationName => officeApplicationName;

	public AddInInfo(string name, string officeAppName)
	{
		addInName = name;
		officeApplicationName = officeAppName;
	}

	public override bool Equals(object obj)
	{
		AddInInfo addInInfo = obj as AddInInfo;
		if (addInInfo == null && addInName == addInInfo.addInName && officeApplicationName == addInInfo.officeApplicationName)
		{
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = new string[2] { addInName, officeApplicationName };
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null)
			{
				stringBuilder.Append(array[i].Length);
				stringBuilder.Append(':');
				stringBuilder.Append(array[i]);
				stringBuilder.Append(':');
			}
		}
		return stringBuilder.ToString()?.GetHashCode() ?? 0;
	}
}
