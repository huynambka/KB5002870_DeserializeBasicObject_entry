using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using Microsoft.Ceres.SearchCore.FastServer.Operations;

namespace Microsoft.Ceres.SearchCore.FastServer;

public class Recorder : IDisposable
{
	private string _path;

	private Stream _stream;

	private IFormatter _formatter;

	public Recorder(string path, IFormatter formatter)
	{
		Init(path, formatter);
	}

	public Recorder(string path)
	{
		Init(path, new BinaryFormatter());
	}

	private void _007ERecorder()
	{
		Lock obj = null;
		Lock obj2 = new Lock(this);
		try
		{
			obj = obj2;
			CloseFile();
			_formatter = null;
		}
		catch
		{
			//try-fault
			((IDisposable)obj).Dispose();
			throw;
		}
		((IDisposable)obj).Dispose();
	}

	public void LogInit(Init i)
	{
		Record("Init:                      : ", i);
	}

	public void LogDoc(Doc d, long docid)
	{
		Record($"Doc: id {docid,19:0}: ", d);
	}

	public void LogPrepareGeneration(PrepareGeneration pg)
	{
		Record("PrepareGeneration:         : ", pg);
	}

	public void LogCommitGeneration(CommitGeneration cg)
	{
		Record($"ComGen: {cg.GenerationId,19:0}: ", cg);
	}

	public void LogCheckpoint(Checkpoint c)
	{
		Record($"Checkp: {c.GenerationId,19:0}: ", c);
	}

	public void LogQuery(Query q)
	{
		Record("Query:                     : ", q);
	}

	public void LogDocSumT(DocSumT d)
	{
		Record("DocSumT:                   : ", d);
	}

	public void LogRefiner(Refiner r)
	{
		Record("Refiner:                   : ", r);
	}

	private void Init(string path, IFormatter formatter)
	{
		Lock obj = null;
		if (!Directory.Exists(_path = path + "\\DebugBin"))
		{
			Directory.CreateDirectory(_path);
		}
		Lock obj2 = new Lock(this);
		try
		{
			obj = obj2;
			OpenFile();
			_formatter = formatter;
		}
		catch
		{
			//try-fault
			((IDisposable)obj).Dispose();
			throw;
		}
		((IDisposable)obj).Dispose();
	}

	private void OpenFile()
	{
		string text = DateTime.UtcNow.ToString("yyyy-MM-dd_HH-mm-ss_fff", CultureInfo.InvariantCulture);
		_stream = File.Open(string.Concat(string.Concat(_path + "\\fsreplay_", text), ".bin"), FileMode.Create, FileAccess.Write, FileShare.Read);
	}

	private void CloseFile()
	{
		_stream.Close();
		((IDisposable)_stream).Dispose();
		_stream = null;
	}

	private void Record(string text, object o)
	{
		Lock obj = null;
		string s = DateTime.UtcNow.ToString("[yyyy-MM-dd HH:mm:ss.fff] ", CultureInfo.InvariantCulture) + text;
		byte[] bytes = Encoding.ASCII.GetBytes(s);
		Lock obj2 = new Lock(this);
		try
		{
			obj = obj2;
			_stream.Write(bytes, 0, bytes.Length);
			_formatter.Serialize(_stream, o);
			_stream.WriteByte(10);
			_stream.Flush();
			if (_stream.Length > 104857600)
			{
				CloseFile();
				OpenFile();
			}
		}
		catch
		{
			//try-fault
			((IDisposable)obj).Dispose();
			throw;
		}
		((IDisposable)obj).Dispose();
	}

	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_007ERecorder();
		}
		else
		{
			base.Finalize();
		}
	}

	public virtual sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}
}
