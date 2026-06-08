using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class ViewState
{
	private const int HashLength = 64;

	internal const string AbandonedValue = "0";

	private static readonly SymmetricAlgorithm _algorithm = Canary.InitializeEncryptionAlgorythm();

	private static void AddViewStateSalt(EnhancedBinaryWriter writer, Solution solution)
	{
		byte[] array = null;
		SolutionIdentity solutionId = solution.Information.SolutionId;
		if (solutionId.Model == SolutionDeploymentModel.Admin)
		{
			FormsService formsService = FormsService.TryGetLocal();
			if ((SPPersistedObject)(object)formsService != (SPPersistedObject)null)
			{
				FormTemplate formTemplate = formsService.FormTemplates.Item(solutionId.Id);
				if ((SPPersistedObject)(object)formTemplate != (SPPersistedObject)null)
				{
					array = formTemplate.PerSolutionViewStateSalt;
				}
			}
		}
		if (array == null)
		{
			array = solution.PerSolutionViewStateSalt;
		}
		writer.WriteArray(array, array.Length);
	}

	private static byte[] EncryptOrDecryptData(bool fEncrypt, byte[] buf, byte[] signature, int start, int length)
	{
		ICryptoTransform transform = (fEncrypt ? _algorithm.CreateEncryptor() : _algorithm.CreateDecryptor());
		using MemoryStream memoryStream = new MemoryStream();
		using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
		{
			cryptoStream.Write(buf, start, length);
			cryptoStream.FlushFinalBlock();
			if (signature != null)
			{
				memoryStream.Write(signature, 0, signature.Length);
			}
		}
		return memoryStream.ToArray();
	}

	internal static string SerializeIntoViewStateString(Solution solution, byte[] sessionState, byte[] sessionVersionState)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using EnhancedBinaryWriter enhancedBinaryWriter = new EnhancedBinaryWriter(memoryStream);
		enhancedBinaryWriter.WriteArray(sessionState, sessionState.Length);
		enhancedBinaryWriter.WriteArray(sessionVersionState, sessionVersionState.Length);
		enhancedBinaryWriter.Write(DateTime.Now.ToUniversalTime().ToString(DateTimeFormatInfo.InvariantInfo));
		AddViewStateSalt(enhancedBinaryWriter, solution);
		enhancedBinaryWriter.Flush();
		memoryStream.Flush();
		byte[] buffer = memoryStream.GetBuffer();
		int num = (int)memoryStream.Length;
		byte[] signature;
		using (SHA512 sHA = new SHA512Managed())
		{
			signature = sHA.ComputeHash(buffer, 0, num);
		}
		buffer = EncryptOrDecryptData(fEncrypt: true, buffer, signature, 0, num);
		return Convert.ToBase64String(buffer, 0, buffer.Length);
	}

	private static void DeserializeFromViewStateString(string viewStateString, out byte[] sessionState, out byte[] sessionVersionState, out string timestamp)
	{
		byte[] array = new byte[64];
		byte[] array2 = Convert.FromBase64String(viewStateString);
		Buffer.BlockCopy(array2, array2.Length - 64, array, 0, 64);
		array2 = EncryptOrDecryptData(fEncrypt: false, array2, null, 0, array2.Length - 64);
		byte[] array3;
		using (SHA512 sHA = new SHA512Managed())
		{
			array3 = sHA.ComputeHash(array2, 0, array2.Length);
		}
		bool flag = array2.Length - 64 < 0 || array3.Length != 64;
		for (int i = 0; i < 64; i++)
		{
			if ((array.Length <= i || array3.Length <= i || array[i] != array3[i]) && !flag)
			{
				flag = true;
			}
		}
		if (flag)
		{
			throw new ViewStateException(InfoPathResourceManager.Ids.SessionInvalidViewStateError);
		}
		using EnhancedBinaryReader enhancedBinaryReader = new EnhancedBinaryReader(new MemoryStream(array2, 0, array2.Length));
		sessionState = enhancedBinaryReader.ReadByteArray();
		sessionVersionState = enhancedBinaryReader.ReadByteArray();
		timestamp = enhancedBinaryReader.ReadString();
		enhancedBinaryReader.ReadByteArray();
	}

	internal static void DeserializeFromViewStateString(string viewStateString, out byte[] serializedSessionState, out byte[] serializedVersionState)
	{
		string timestamp = null;
		DeserializeFromViewStateString(viewStateString, out serializedSessionState, out serializedVersionState, out timestamp);
		if (!FormsServiceHelper.AllowViewState)
		{
			throw new ViewStateException(InfoPathResourceManager.Ids.SessionInvalidViewStateError);
		}
	}

	internal static bool IsViewStatePermitted()
	{
		return FormsServiceHelper.AllowViewState;
	}

	internal static bool ShouldSaveAsViewState(byte[] serializedState, byte[] serializedVersionState, bool incomingWasSql)
	{
		if (incomingWasSql)
		{
			if (FormsServiceHelper.AllowViewState)
			{
				return serializedState.Length + serializedVersionState.Length <= 3 * FormsServiceHelper.ViewStateThreshold / 4;
			}
			return false;
		}
		if (FormsServiceHelper.AllowViewState)
		{
			return serializedState.Length + serializedVersionState.Length <= FormsServiceHelper.ViewStateThreshold;
		}
		return false;
	}
}
