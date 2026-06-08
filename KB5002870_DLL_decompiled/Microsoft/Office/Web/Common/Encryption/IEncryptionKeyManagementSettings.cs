using System;

namespace Microsoft.Office.Web.Common.Encryption;

public interface IEncryptionKeyManagementSettings
{
	string RootDirectorySetting { get; }

	Func<long> KeyVersionSettingCallBack { get; }

	Func<bool> IsReadEncryptedEnabledCallback { get; }

	Func<bool> IsWriteEncryptedEnabledCallback { get; }

	Func<bool> IsReadUnencryptedEnabledCallback { get; }

	Func<bool> IsWritingKeysToDiskEnabledCallback { get; }
}
