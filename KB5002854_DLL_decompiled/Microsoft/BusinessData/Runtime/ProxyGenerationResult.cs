using System;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;

namespace Microsoft.BusinessData.Runtime;

[DataContract]
public sealed class ProxyGenerationResult
{
	private static HashAlgorithm hashAlgorithm = SHA256.Create();

	[DataMember]
	private string sourceCode;

	private Assembly assembly;

	[DataMember]
	private byte[] compiledBytes;

	[DataMember]
	private byte[] fingerprint;

	public string SourceCode
	{
		get
		{
			return sourceCode;
		}
		set
		{
			sourceCode = value;
		}
	}

	public Assembly Assembly
	{
		get
		{
			return assembly;
		}
		set
		{
			assembly = value;
		}
	}

	public byte[] CompiledBytes
	{
		get
		{
			return compiledBytes;
		}
		set
		{
			compiledBytes = value;
		}
	}

	public byte[] Fingerprint
	{
		get
		{
			if (fingerprint != null || (sourceCode == null && compiledBytes == null))
			{
				return fingerprint;
			}
			if (sourceCode != null)
			{
				byte[] bytes = Encoding.Unicode.GetBytes(sourceCode);
				return hashAlgorithm.ComputeHash(bytes);
			}
			if (compiledBytes != null)
			{
				return hashAlgorithm.ComputeHash(compiledBytes);
			}
			throw new InvalidProgramException();
		}
		set
		{
			fingerprint = value;
		}
	}

	public bool IsValid
	{
		get
		{
			if (!(assembly != null))
			{
				if (compiledBytes != null)
				{
					return compiledBytes.Length > 0;
				}
				return false;
			}
			return true;
		}
	}
}
