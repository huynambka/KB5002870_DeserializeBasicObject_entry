using System;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;
using Cobalt.SerializationElements.FilterMax;

namespace Cobalt;

public class SignatureGenerator : ICobaltSerializable
{
	private long _currentSignatureDataLength;

	private readonly uint[] _inputBuffer = new uint[16];

	private int _inputBufferFilledInBytes;

	private uint _a;

	private uint _b;

	private uint _c;

	private uint _d;

	public static byte[] ComputeSignature(byte[] inputBuffer)
	{
		SignatureGenerator signatureGenerator = new SignatureGenerator();
		signatureGenerator.Add(inputBuffer, 0, inputBuffer.Length);
		return signatureGenerator.GetSignature();
	}

	public SignatureGenerator()
	{
		Reset();
	}

	public void Reset()
	{
		_a = 1732584193u;
		_b = 4023233417u;
		_c = 2562383102u;
		_d = 271733878u;
		_currentSignatureDataLength = 0L;
	}

	public void Add(byte[] data, int offset, int count)
	{
		checked
		{
			while (count > 0)
			{
				int num = Math.Min(count, 64 - _inputBufferFilledInBytes);
				Buffer.BlockCopy(data, offset, _inputBuffer, _inputBufferFilledInBytes, num);
				_inputBufferFilledInBytes += num;
				offset += num;
				count -= num;
				_currentSignatureDataLength += num;
				if (_inputBufferFilledInBytes >= 64)
				{
					UpdateComponentsFromBuffer(_inputBuffer, ref _a, ref _b, ref _c, ref _d);
					_inputBufferFilledInBytes = 0;
				}
			}
		}
	}

	public byte[] GetSignature()
	{
		checked
		{
			using (ComponentTracer.Create(ComponentId.FilterMaxUnitOfChangeAnalysis, Log.Level.Verbose, "GetSignature", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\RdcUnitOfChange.cs", 1430))
			{
				long num = ((unchecked(_currentSignatureDataLength % 64) < 56) ? (56 - unchecked(_currentSignatureDataLength % 64)) : (120 - unchecked(_currentSignatureDataLength % 64))) + 8;
				byte[] array = new byte[num];
				array[0] = 128;
				BitConverter.GetBytes(_currentSignatureDataLength * 8).CopyTo(array, array.Length - 8);
				Add(array, 0, array.Length);
				if (_inputBufferFilledInBytes != 0)
				{
					throw new CatastrophicBugException();
				}
				byte[] array2 = new byte[16];
				BitConverter.GetBytes(_a).CopyTo(array2, 0);
				BitConverter.GetBytes(_b).CopyTo(array2, 4);
				BitConverter.GetBytes(_c).CopyTo(array2, 8);
				BitConverter.GetBytes(_d).CopyTo(array2, 12);
				Reset();
				return array2;
			}
		}
	}

	private static void UpdateComponentsFromBuffer(uint[] x, ref uint a, ref uint b, ref uint c, ref uint d)
	{
		uint num = a;
		uint num2 = b;
		uint num3 = c;
		uint num4 = d;
		uint num5 = a + ((b & c) | (~b & d)) + x[0];
		a = (num5 << 3) | (num5 >> 29);
		num5 = d + ((a & b) | (~a & c)) + x[1];
		d = (num5 << 7) | (num5 >> 25);
		num5 = c + ((d & a) | (~d & b)) + x[2];
		c = (num5 << 11) | (num5 >> 21);
		num5 = b + ((c & d) | (~c & a)) + x[3];
		b = (num5 << 19) | (num5 >> 13);
		num5 = a + ((b & c) | (~b & d)) + x[4];
		a = (num5 << 3) | (num5 >> 29);
		num5 = d + ((a & b) | (~a & c)) + x[5];
		d = (num5 << 7) | (num5 >> 25);
		num5 = c + ((d & a) | (~d & b)) + x[6];
		c = (num5 << 11) | (num5 >> 21);
		num5 = b + ((c & d) | (~c & a)) + x[7];
		b = (num5 << 19) | (num5 >> 13);
		num5 = a + ((b & c) | (~b & d)) + x[8];
		a = (num5 << 3) | (num5 >> 29);
		num5 = d + ((a & b) | (~a & c)) + x[9];
		d = (num5 << 7) | (num5 >> 25);
		num5 = c + ((d & a) | (~d & b)) + x[10];
		c = (num5 << 11) | (num5 >> 21);
		num5 = b + ((c & d) | (~c & a)) + x[11];
		b = (num5 << 19) | (num5 >> 13);
		num5 = a + ((b & c) | (~b & d)) + x[12];
		a = (num5 << 3) | (num5 >> 29);
		num5 = d + ((a & b) | (~a & c)) + x[13];
		d = (num5 << 7) | (num5 >> 25);
		num5 = c + ((d & a) | (~d & b)) + x[14];
		c = (num5 << 11) | (num5 >> 21);
		num5 = b + ((c & d) | (~c & a)) + x[15];
		b = (num5 << 19) | (num5 >> 13);
		num5 = a + ((b & c) | (b & d) | (c & d)) + x[0] + 1518500249;
		a = (num5 << 3) | (num5 >> 29);
		num5 = d + ((a & b) | (a & c) | (b & c)) + x[4] + 1518500249;
		d = (num5 << 5) | (num5 >> 27);
		num5 = c + ((d & a) | (d & b) | (a & b)) + x[8] + 1518500249;
		c = (num5 << 9) | (num5 >> 23);
		num5 = b + ((c & d) | (c & a) | (d & a)) + x[12] + 1518500249;
		b = (num5 << 13) | (num5 >> 19);
		num5 = a + ((b & c) | (b & d) | (c & d)) + x[1] + 1518500249;
		a = (num5 << 3) | (num5 >> 29);
		num5 = d + ((a & b) | (a & c) | (b & c)) + x[5] + 1518500249;
		d = (num5 << 5) | (num5 >> 27);
		num5 = c + ((d & a) | (d & b) | (a & b)) + x[9] + 1518500249;
		c = (num5 << 9) | (num5 >> 23);
		num5 = b + ((c & d) | (c & a) | (d & a)) + x[13] + 1518500249;
		b = (num5 << 13) | (num5 >> 19);
		num5 = a + ((b & c) | (b & d) | (c & d)) + x[2] + 1518500249;
		a = (num5 << 3) | (num5 >> 29);
		num5 = d + ((a & b) | (a & c) | (b & c)) + x[6] + 1518500249;
		d = (num5 << 5) | (num5 >> 27);
		num5 = c + ((d & a) | (d & b) | (a & b)) + x[10] + 1518500249;
		c = (num5 << 9) | (num5 >> 23);
		num5 = b + ((c & d) | (c & a) | (d & a)) + x[14] + 1518500249;
		b = (num5 << 13) | (num5 >> 19);
		num5 = a + ((b & c) | (b & d) | (c & d)) + x[3] + 1518500249;
		a = (num5 << 3) | (num5 >> 29);
		num5 = d + ((a & b) | (a & c) | (b & c)) + x[7] + 1518500249;
		d = (num5 << 5) | (num5 >> 27);
		num5 = c + ((d & a) | (d & b) | (a & b)) + x[11] + 1518500249;
		c = (num5 << 9) | (num5 >> 23);
		num5 = b + ((c & d) | (c & a) | (d & a)) + x[15] + 1518500249;
		b = (num5 << 13) | (num5 >> 19);
		num5 = a + (b ^ c ^ d) + x[0] + 1859775393;
		a = (num5 << 3) | (num5 >> 29);
		num5 = d + (a ^ b ^ c) + x[8] + 1859775393;
		d = (num5 << 9) | (num5 >> 23);
		num5 = c + (d ^ a ^ b) + x[4] + 1859775393;
		c = (num5 << 11) | (num5 >> 21);
		num5 = b + (c ^ d ^ a) + x[12] + 1859775393;
		b = (num5 << 15) | (num5 >> 17);
		num5 = a + (b ^ c ^ d) + x[2] + 1859775393;
		a = (num5 << 3) | (num5 >> 29);
		num5 = d + (a ^ b ^ c) + x[10] + 1859775393;
		d = (num5 << 9) | (num5 >> 23);
		num5 = c + (d ^ a ^ b) + x[6] + 1859775393;
		c = (num5 << 11) | (num5 >> 21);
		num5 = b + (c ^ d ^ a) + x[14] + 1859775393;
		b = (num5 << 15) | (num5 >> 17);
		num5 = a + (b ^ c ^ d) + x[1] + 1859775393;
		a = (num5 << 3) | (num5 >> 29);
		num5 = d + (a ^ b ^ c) + x[9] + 1859775393;
		d = (num5 << 9) | (num5 >> 23);
		num5 = c + (d ^ a ^ b) + x[5] + 1859775393;
		c = (num5 << 11) | (num5 >> 21);
		num5 = b + (c ^ d ^ a) + x[13] + 1859775393;
		b = (num5 << 15) | (num5 >> 17);
		num5 = a + (b ^ c ^ d) + x[3] + 1859775393;
		a = (num5 << 3) | (num5 >> 29);
		num5 = d + (a ^ b ^ c) + x[11] + 1859775393;
		d = (num5 << 9) | (num5 >> 23);
		num5 = c + (d ^ a ^ b) + x[7] + 1859775393;
		c = (num5 << 11) | (num5 >> 21);
		num5 = b + (c ^ d ^ a) + x[15] + 1859775393;
		b = (num5 << 15) | (num5 >> 17);
		a += num;
		b += num2;
		c += num3;
		d += num4;
	}

	public static SignatureGenerator Deserialize(SerializationReader reader)
	{
		SignatureGeneratorElement element = SignatureGeneratorElement.Deserialize(reader);
		return new SignatureGenerator(element);
	}

	private SignatureGenerator(SignatureGeneratorElement element)
	{
		Buffer.BlockCopy(element.Buffer, 0, _inputBuffer, 0, element.Buffer.Length);
		_inputBufferFilledInBytes = element.Buffer.Length;
		checked
		{
			_currentSignatureDataLength = (long)element.CurrentInputLength;
			_a = (uint)element.A;
			_b = (uint)element.B;
			_c = (uint)element.C;
			_d = (uint)element.D;
		}
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		byte[] array = new byte[_inputBufferFilledInBytes];
		Buffer.BlockCopy(_inputBuffer, 0, array, 0, _inputBufferFilledInBytes);
		writer.Write(new SignatureGeneratorElement
		{
			Buffer = array,
			CurrentInputLength = checked((ulong)_currentSignatureDataLength),
			A = _a,
			B = _b,
			C = _c,
			D = _d
		}, idOfRootElement);
	}
}
