using System.Globalization;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.CommandLine;

internal class ContentDBValidator : ParameterValidator
{
	public override string Validate(Field[] fields)
	{
		string strFailureMessage = base.Validate(fields);
		if (strFailureMessage == null)
		{
			ValidatedValue(fields[0].Value, ref strFailureMessage);
		}
		return strFailureMessage;
	}

	internal override object ValidatedValue(string strIn, ref string strFailureMessage)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		string[] array = strIn.Split(':');
		string text = null;
		string text2 = string.Empty;
		string text3 = strIn;
		if (array.Length == 2)
		{
			text = array[0];
			text3 = array[1];
			array = text.Split('\\');
			if (array.Length == 2)
			{
				text = array[0];
				text2 = array[1];
			}
		}
		SPServer val = ((text == null) ? SPServer.Local : ((SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers)[text]);
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			strFailureMessage = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("Validator_ContentDB_Error_InvalidContentDBServer"), new object[1] { text });
			return null;
		}
		((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPDatabaseService>();
		SPDatabaseServiceInstanceCollection val2 = new SPDatabaseServiceInstanceCollection(val);
		SPDatabaseServiceInstance val3 = ((SPPersistedObjectCollection<SPDatabaseServiceInstance>)(object)val2)[text2];
		if ((SPPersistedObject)(object)val3 == (SPPersistedObject)null)
		{
			strFailureMessage = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("Validator_ContentDB_Error_InvalidContentDBInstance"), new object[1] { text2 });
			return null;
		}
		SPContentDatabase value = ((SPPersistedObjectCollection<SPDatabase>)(object)val3.Databases).GetValue<SPContentDatabase>(text3);
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			strFailureMessage = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("Validator_ContentDB_Error_InvalidContentDB"), new object[1] { text3 });
			return null;
		}
		return value;
	}
}
