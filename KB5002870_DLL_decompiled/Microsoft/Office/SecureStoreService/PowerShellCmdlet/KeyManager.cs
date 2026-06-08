using System;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.SecureStoreService.Server.KeyManagement;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

internal sealed class KeyManager
{
	private string _connectionString;

	private SecureString _passPhrase;

	private byte[] checksum;

	private byte[] encryptedKey;

	internal KeyManager(SecureString passPhrase, string connectionString)
	{
		_passPhrase = passPhrase;
		_connectionString = connectionString;
	}

	internal static void GetEncryptedMasterKey(string connectionString, out byte[] encryptedMasterKey, out byte[] initializationVector, out byte[] checksum)
	{
		encryptedMasterKey = null;
		initializationVector = null;
		checksum = null;
		using SqlConnection sqlConnection = new SqlConnection(connectionString);
		SqlCommand masterSecretKeyCommand = CommandBuilder.GetMasterSecretKeyCommand();
		masterSecretKeyCommand.Connection = sqlConnection;
		sqlConnection.Open();
		try
		{
			SqlParameter paramReturn = CommandBuilder.SetReturnParameter(masterSecretKeyCommand.Parameters);
			masterSecretKeyCommand.ExecuteNonQuery();
			Helper.ValidateSqlReturnValue(masterSecretKeyCommand, paramReturn, null, string.Empty);
			encryptedMasterKey = (byte[])masterSecretKeyCommand.Parameters["@EncryptedKey"].Value;
			initializationVector = (byte[])masterSecretKeyCommand.Parameters["@IV"].Value;
			checksum = (byte[])masterSecretKeyCommand.Parameters["@CheckSum"].Value;
		}
		catch (SqlException ex)
		{
			throw new SecureStoreServiceException(Resources.GetResourceString("DatabaseReadError", connectionString, ex.Message), ex);
		}
		finally
		{
			masterSecretKeyCommand.Dispose();
		}
	}

	internal byte[] GetChecksum()
	{
		if (encryptedKey == null)
		{
			GetEncryptedMasterKey();
		}
		return checksum;
	}

	internal byte[] GetEncryptedMasterKey()
	{
		if (encryptedKey == null)
		{
			byte[] array = null;
			byte[] encryptedMasterKey = null;
			byte[] initializationVector = null;
			byte[] array2 = null;
			byte[] array3 = null;
			try
			{
				GetEncryptedMasterKey(_connectionString, out encryptedMasterKey, out initializationVector, out array3);
				string passPhrase = StringFromSecureString(_passPhrase);
				array = CryptoHelper.GetPassPhraseHash(passPhrase);
				array2 = CryptoHelper.Decrypt(encryptedMasterKey, array, initializationVector);
				encryptedKey = CryptoHelper.EncryptUsingDpApi(array2);
				checksum = array3;
				if (encryptedKey != null)
				{
					_passPhrase.Dispose();
					_passPhrase = null;
				}
			}
			catch (InvalidMasterKeyException innerException)
			{
				throw new SecureStoreServiceException(Resources.GetResourceString("InvalidPassPhraseError"), (Exception)(object)innerException);
			}
			finally
			{
				ClearArray(encryptedMasterKey);
				ClearArray(array);
				ClearArray(array2);
			}
		}
		return encryptedKey;
	}

	private static void ClearArray(byte[] array)
	{
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = 0;
			}
		}
	}

	private static string StringFromSecureString(SecureString secureStr)
	{
		IntPtr ptr = (IntPtr)0;
		string empty = string.Empty;
		try
		{
			ptr = Marshal.SecureStringToBSTR(secureStr);
			return Marshal.PtrToStringBSTR(ptr);
		}
		finally
		{
			Marshal.FreeBSTR(ptr);
		}
	}
}
