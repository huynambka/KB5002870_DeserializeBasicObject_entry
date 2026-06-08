using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public abstract class ComparableHealthFormat
{
	public class ReportedHealthObject : IComparable<ReportedHealthObject>
	{
		private readonly short CategoryId;

		private readonly string CategoryName;

		private readonly string WatchdogAgentType;

		private readonly HealthStatus Status;

		private readonly int Severity;

		private readonly string Message;

		private readonly IReadOnlyDictionary<string, string> AdditionalParameters;

		public ReportedHealthObject(short categoryId, string categoryName, string watchdogAgentType, HealthStatus status, int severity, string message, IReadOnlyDictionary<string, string> additionalParameters)
		{
			CategoryId = categoryId;
			CategoryName = categoryName;
			WatchdogAgentType = watchdogAgentType;
			Status = status;
			Severity = severity;
			Message = message;
			AdditionalParameters = additionalParameters;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("CategoryId: {0}\n", CategoryId);
			stringBuilder.AppendFormat("CategoryName: {0}\n", CategoryName);
			stringBuilder.AppendFormat("WatchdogAgentType: {0}\n", WatchdogAgentType);
			stringBuilder.AppendFormat("HealthStatus: {0}\n", Status);
			stringBuilder.AppendFormat("Severity: {0}\n", Severity);
			stringBuilder.AppendFormat("Message: {0}\n", Message);
			List<string> list = AdditionalParameters.Keys.ToList();
			list.Sort();
			foreach (string item in list)
			{
				stringBuilder.AppendFormat("\t{0}: {1}\n", item, AdditionalParameters[item]);
			}
			return stringBuilder.ToString();
		}

		public int CompareTo(ReportedHealthObject obj)
		{
			if (!(obj == null))
			{
				return CategoryId.CompareTo(obj.CategoryId);
			}
			return 1;
		}

		public override bool Equals(object obj)
		{
			ReportedHealthObject other = obj as ReportedHealthObject;
			string value;
			if (other != null && CategoryId == other.CategoryId && CategoryName == other.CategoryName && WatchdogAgentType == other.WatchdogAgentType && Status == other.Status && Severity == other.Severity && string.Equals(Message, other.Message, StringComparison.OrdinalIgnoreCase) && AdditionalParameters.Count == other.AdditionalParameters.Count)
			{
				return AdditionalParameters.Keys.All((string k) => other.AdditionalParameters.TryGetValue(k, out value) && string.Equals(AdditionalParameters[k], value, StringComparison.OrdinalIgnoreCase));
			}
			return false;
		}

		public override int GetHashCode()
		{
			return ToString().GetHashCode();
		}

		public static bool operator ==(ReportedHealthObject obj1, ReportedHealthObject obj2)
		{
			return obj1?.Equals(obj2) ?? ((object)obj2 == null);
		}

		public static bool operator !=(ReportedHealthObject obj1, ReportedHealthObject obj2)
		{
			if (!(obj1 == null))
			{
				return !obj1.Equals(obj2);
			}
			return !(obj2 == null);
		}

		public static bool operator <(ReportedHealthObject obj1, ReportedHealthObject obj2)
		{
			if (!(obj1 == null))
			{
				return obj1.CompareTo(obj2) == -1;
			}
			return true;
		}

		public static bool operator >(ReportedHealthObject obj1, ReportedHealthObject obj2)
		{
			if (!(obj1 == null))
			{
				return obj1.CompareTo(obj2) == 1;
			}
			return false;
		}
	}

	public abstract ReportedHealthObject CreateHealthObject(object reportingObject);
}
