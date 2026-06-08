using System;
using System.Linq;
using System.Text;
using Microsoft.Office.Server.Search.Administration.ContentPush.Wrappers;

namespace Microsoft.Office.Server.Search.Administration.ContentPush;

internal static class CertificateNaming
{
	private const string Organization = "Search-Content-Service";

	internal static bool IsOurCertificate(ICertificateWrapper certificate)
	{
		return IsOurCertificate(certificate.Subject);
	}

	internal static bool IsOurCertificate(string subject)
	{
		if (subject == null)
		{
			return false;
		}
		string text = subject.Replace(" ", string.Empty);
		if (text.EndsWith(",O=Search-Content-Service") && text.Contains("OU=SCS-"))
		{
			return text.StartsWith("OU=");
		}
		return false;
	}

	internal static string GenerateSubject(Guid tenant, string farmLabel)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!Guid.Empty.Equals(tenant))
		{
			stringBuilder.Append("OU=");
			stringBuilder.Append(tenant);
			stringBuilder.Append(',');
		}
		stringBuilder.Append("OU=SCS-");
		stringBuilder.Append(farmLabel);
		stringBuilder.Append(",O=");
		stringBuilder.Append("Search-Content-Service");
		return stringBuilder.ToString();
	}

	internal static string GenerateSubject(string farmLabel)
	{
		return GenerateSubject(Guid.Empty, farmLabel);
	}

	internal static void ParseSubject(string subject, out Guid tenant, out string farmLabel)
	{
		if (string.IsNullOrEmpty(subject) || !IsOurCertificate(subject))
		{
			throw new ArgumentException("Not our certificate", "subject");
		}
		string[] array = subject.Split(',');
		if (array.Length == 2)
		{
			tenant = Guid.Empty;
			farmLabel = ParseFarmLabel(array[0]);
			return;
		}
		if (array.Length == 3)
		{
			tenant = ParseTenant(array[0]);
			farmLabel = ParseFarmLabel(array[1]);
			return;
		}
		throw new ArgumentException("Illegal format of subject", "subject");
	}

	private static Guid ParseTenant(string tenantPart)
	{
		string[] array = tenantPart.Split('=');
		if (array.Length != 2)
		{
			throw new ArgumentException("Expect only one '=' in tenant part of subject", "tenantPart");
		}
		return Guid.Parse(array.Last());
	}

	private static string ParseFarmLabel(string farmLabelPart)
	{
		string[] array = farmLabelPart.Split(new char[1] { '-' }, 2);
		if (array.Length != 2)
		{
			throw new ArgumentException("Expect at least one '-' in farmLabel part of subject", "farmLabelPart");
		}
		return array[1];
	}

	public static bool SubjectsEquals(string subject1, string subject2)
	{
		if (subject1 == null)
		{
			return false;
		}
		if (subject2 == null)
		{
			return false;
		}
		string a = subject1.Replace(" ", "").ToLowerInvariant();
		string b = subject2.Replace(" ", "").ToLowerInvariant();
		return string.Equals(a, b);
	}
}
