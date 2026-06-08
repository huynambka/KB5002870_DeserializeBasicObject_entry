using System;
using System.Text;
using Microsoft.Office.Server.Search;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Search.Administration.CommandLine;

internal class ActionParameter : Parameter
{
	internal Action Action
	{
		get
		{
			if (string.IsNullOrEmpty(GetValue()))
			{
				return Action.None;
			}
			try
			{
				return (Action)Enum.Parse(typeof(Action), GetValue(), ignoreCase: true);
			}
			catch (ArgumentException)
			{
				return Action.None;
			}
		}
	}

	internal ActionParameter()
		: base("action", new Field(null, required: false), new RegexValidator("^list$|^start$|^stop$"))
	{
	}

	internal override bool Run(ref StringBuilder output)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		SearchServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)SPServer.Local.ServiceInstances).GetValue<SearchServiceInstance>();
		value = ((SPPersistedObject)value).Clone() as SearchServiceInstance;
		SPObjectStatus status = ((SPPersistedObject)value).Status;
		try
		{
			if (Action == Action.List)
			{
				List(ref output);
			}
			else if (Action != Action.Stop)
			{
				if (Action == Action.Start)
				{
					((SPPersistedObject)value).Status = (SPObjectStatus)4;
					try
					{
						((SPPersistedObject)value).Update();
					}
					catch (SPUpdatedConcurrencyException)
					{
						value = ((SPPersistedObject)value).Clone() as SearchServiceInstance;
						((SPPersistedObject)value).Status = (SPObjectStatus)4;
						((SPPersistedObject)value).Update();
					}
				}
				try
				{
					((SPPersistedObject)value).Provision();
				}
				catch (SPUpdatedConcurrencyException)
				{
					value = ((SPPersistedObject)value).Clone() as SearchServiceInstance;
					((SPPersistedObject)value).Provision();
				}
			}
			else
			{
				((SPPersistedObject)value).Status = (SPObjectStatus)3;
				try
				{
					((SPPersistedObject)value).Update();
				}
				catch (SPUpdatedConcurrencyException)
				{
					value = ((SPPersistedObject)value).Clone() as SearchServiceInstance;
					((SPPersistedObject)value).Status = (SPObjectStatus)3;
					((SPPersistedObject)value).Update();
				}
				try
				{
					((SPPersistedObject)value).Unprovision();
				}
				catch (SPUpdatedConcurrencyException)
				{
					value = ((SPPersistedObject)value).Clone() as SearchServiceInstance;
					((SPPersistedObject)value).Unprovision();
				}
			}
		}
		catch (Exception ex5)
		{
			output.Append(" ");
			output.Append(string.Format(StringResourceManager.GetString(LocStringId.stsadm_actionfailed), GetValue()));
			output.Append(" ");
			string message = ex5.Message;
			if (string.IsNullOrEmpty(message) && ex5.InnerException != null && !string.IsNullOrEmpty(ex5.InnerException.Message))
			{
				message = ex5.InnerException.Message;
			}
			output.Append(message);
			((SPPersistedObject)value).Status = status;
			try
			{
				((SPPersistedObject)value).Update();
			}
			catch (SPUpdatedConcurrencyException)
			{
				value = ((SPPersistedObject)value).Clone() as SearchServiceInstance;
				((SPPersistedObject)value).Status = status;
				((SPPersistedObject)value).Update();
			}
			return false;
		}
		return true;
	}

	private void List(ref StringBuilder output)
	{
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		SearchService service = SearchService.GetService(null);
		output.Append(StringResourceManager.GetString(LocStringId.stsadm_ContactEmail));
		output.Append(" ");
		output.AppendLine(service.ContactEmail);
		output.Append(StringResourceManager.GetString(LocStringId.stsadm_FarmServiceAccount));
		output.Append(" ");
		output.AppendLine(((SPWindowsService)service).ProcessIdentity.Username);
		output.Append(StringResourceManager.GetString(LocStringId.stsadm_FarmPerformanceLevel));
		output.Append(" ");
		output.AppendLine(service.PerformanceLevel.ToString());
		SearchServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)SPServer.Local.ServiceInstances).GetValue<SearchServiceInstance>();
		foreach (SPServiceInstance item in (SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)service).Instances)
		{
			SearchServiceInstance searchServiceInstance = item as SearchServiceInstance;
			if ((SPPersistedObject)(object)searchServiceInstance != (SPPersistedObject)null)
			{
				output.AppendLine();
				if ((SPPersistedObject)(object)value == (SPPersistedObject)(object)searchServiceInstance)
				{
					output.Append("*");
				}
				output.Append(((SPPersistedObject)((SPServiceInstance)searchServiceInstance).Server).Name);
				output.AppendLine(":");
				output.Append("  ");
				output.Append(StringResourceManager.GetString(LocStringId.stsadm_Status));
				output.Append(" ");
				output.AppendLine(((object)((SPPersistedObject)searchServiceInstance).Status).ToString());
			}
		}
	}

	private void PrintLongString(StringBuilder output, string description, string longString)
	{
		output.Append(description);
		if (longString == null || longString.Trim().Length == 0)
		{
			output.AppendLine();
			return;
		}
		int length = description.Length;
		if (!string.IsNullOrEmpty(longString) && longString.Length > 79 - length)
		{
			output.AppendLine(longString.Substring(0, 79 - length));
			longString = string.Empty.PadLeft(length) + longString.Substring(79 - length);
			if (longString.Length > 79)
			{
				output.AppendLine(longString.Substring(0, 79));
				longString = string.Empty.PadLeft(length) + longString.Substring(79);
			}
		}
		output.AppendLine(longString);
	}
}
