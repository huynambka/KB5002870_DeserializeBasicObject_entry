using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

[Serializable]
public class EditorsTableEntry : IDiagnosticDumpable
{
	public DateTime DtTimeout { get; private set; }

	public Guid ClientId { get; private set; }

	public string UserName { get; private set; }

	public string UserLogin { get; private set; }

	public string SipAddress { get; private set; }

	public string EmailAddress { get; private set; }

	public bool HasEditPermission { get; private set; }

	public DoNotUseThisImmutableDictionary<string, Atom> Properties { get; private set; }

	public FormattedString DiagnosticDumpName => "Editors Table Entry";

	public EditorsTableEntry(EditorsTableEntryNew entry)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		DtTimeout = entry.DtTimeout;
		ClientId = entry.ClientId.ToGuid();
		UserName = entry.UserName;
		UserLogin = entry.UserLogin;
		SipAddress = entry.SipAddress;
		EmailAddress = entry.EmailAddress;
		HasEditPermission = entry.HasEditPermission;
		DoNotUseThisImmutableDictionary<string, Atom>.Builder builder = DoNotUseThisImmutableDictionary<string, Atom>.Empty.ToBuilder();
		Enumerator<string, PropertyValue> enumerator = entry.Properties.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<string, PropertyValue> current = enumerator.Current;
				if (!(current.Value is BinaryPropertyValue binaryPropertyValue))
				{
					throw new ErrorExceptionTag(36455425u, ErrorValue.PropertyNotCorrectType);
				}
				builder.Add(current.Key, binaryPropertyValue.Value);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
		Properties = builder.ToImmutable();
	}

	public EditorsTableEntryNew GetEditorsTableEntryNew()
	{
		return new EditorsTableEntryNew(DtTimeout, new ArrayGuid(ClientId), UserName, UserLogin, SipAddress, EmailAddress, HasEditPermission, ImmutableDictionary.CreateRange<string, PropertyValue>(Properties.Select((KeyValuePair<string, Atom> kv) => new KeyValuePair<string, PropertyValue>(kv.Key, new BinaryPropertyValue(kv.Value)))));
	}

	public EditorsTableEntry(DateTime dtTimeout, ArrayGuid clientId, string userName, string userLogin, string sipAddress, string emailAddress, bool hasEditPermission = false, DoNotUseThisImmutableDictionary<string, Atom> properties = null)
	{
		DtTimeout = dtTimeout;
		ClientId = clientId.ToGuid();
		UserName = userName;
		UserLogin = userLogin;
		SipAddress = sipAddress;
		EmailAddress = emailAddress;
		HasEditPermission = hasEditPermission;
		Properties = properties ?? DoNotUseThisImmutableDictionary<string, Atom>.Empty;
	}

	public static EditorsTableEntry CreateFromCopy(EditorsTableEntry copyFrom, DateTime? dtTimeout = null, ArrayGuid? clientId = null, string userName = null, string userLogin = null, string sipAddress = null, string emailAddress = null, bool? hasEditPermission = false, DoNotUseThisImmutableDictionary<string, Atom> properties = null)
	{
		EditorsTableEntry editorsTableEntry = new EditorsTableEntry();
		editorsTableEntry.DtTimeout = dtTimeout ?? copyFrom.DtTimeout;
		editorsTableEntry.ClientId = (clientId.HasValue ? clientId.Value.ToGuid() : copyFrom.ClientId);
		editorsTableEntry.UserName = userName ?? copyFrom.UserName;
		editorsTableEntry.UserLogin = userLogin ?? copyFrom.UserLogin;
		editorsTableEntry.SipAddress = sipAddress ?? copyFrom.SipAddress;
		editorsTableEntry.EmailAddress = emailAddress ?? copyFrom.EmailAddress;
		editorsTableEntry.HasEditPermission = hasEditPermission ?? copyFrom.HasEditPermission;
		editorsTableEntry.Properties = properties ?? copyFrom.Properties;
		return editorsTableEntry;
	}

	private EditorsTableEntry()
	{
	}

	public bool HasTimedOut()
	{
		return HasTimedOut(DateTime.UtcNow);
	}

	public bool HasTimedOut(DateTime timeNow)
	{
		return timeNow >= DtTimeout;
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Timeout", DtTimeout);
		diagnosticDumpTable.AddRow("ClientId", ClientId);
		diagnosticDumpTable.AddRow("UserName", UserName);
		diagnosticDumpTable.AddRow("UserLogin", UserLogin);
		diagnosticDumpTable.AddRow("SipAddress", SipAddress);
		diagnosticDumpTable.AddRow("EmailAddress", EmailAddress);
		diagnosticDumpTable.AddRow("HasEditPermission", HasEditPermission);
		if (Properties != null)
		{
			foreach (KeyValuePair<string, Atom> property in Properties)
			{
				diagnosticDumpTable.AddRow(property.Key, property.Value);
			}
		}
		return diagnosticDumpTable;
	}
}
