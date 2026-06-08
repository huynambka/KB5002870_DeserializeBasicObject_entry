using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using AngleSharp.Dom.Io;
using AngleSharp.Extensions;
using AngleSharp.Html.Submitters;

namespace AngleSharp.Html;

public sealed class FormDataSet : IEnumerable<string>, IEnumerable
{
	private readonly List<FormDataSetEntry> _entries;

	private string _boundary;

	public string Boundary => _boundary;

	public FormDataSet()
	{
		_boundary = Guid.NewGuid().ToString();
		_entries = new List<FormDataSetEntry>();
	}

	public Stream AsMultipart(Encoding encoding = null)
	{
		return BuildRequestContent(encoding, delegate(StreamWriter stream)
		{
			Connect(new MultipartFormDataSetVisitor(stream.Encoding, _boundary), stream);
		});
	}

	public Stream AsUrlEncoded(Encoding encoding = null)
	{
		return BuildRequestContent(encoding, delegate(StreamWriter stream)
		{
			Connect(new UrlEncodedFormDataSetVisitor(stream.Encoding), stream);
		});
	}

	public Stream AsPlaintext(Encoding encoding = null)
	{
		return BuildRequestContent(encoding, delegate(StreamWriter stream)
		{
			Connect(new PlaintextFormDataSetVisitor(), stream);
		});
	}

	public Stream AsJson()
	{
		return BuildRequestContent(TextEncoding.Utf8, delegate(StreamWriter stream)
		{
			Connect(new JsonFormDataSetVisitor(), stream);
		});
	}

	public Stream As(IFormSubmitter submitter, Encoding encoding = null)
	{
		return BuildRequestContent(encoding, delegate(StreamWriter stream)
		{
			Connect(submitter, stream);
		});
	}

	public void Append(string name, string value, string type)
	{
		if (type.Isi(TagNames.Textarea))
		{
			name = name.NormalizeLineEndings();
			value = value.NormalizeLineEndings();
		}
		_entries.Add(new TextDataSetEntry(name, value, type));
	}

	public void Append(string name, IFile value, string type)
	{
		if (type.Isi(InputTypeNames.File))
		{
			name = name.NormalizeLineEndings();
		}
		_entries.Add(new FileDataSetEntry(name, value, type));
	}

	private Stream BuildRequestContent(Encoding encoding, Action<StreamWriter> process)
	{
		encoding = encoding ?? TextEncoding.Utf8;
		MemoryStream memoryStream = new MemoryStream();
		FixPotentialBoundaryCollisions(encoding);
		ReplaceCharset(encoding);
		StreamWriter streamWriter = new StreamWriter(memoryStream, encoding);
		process(streamWriter);
		streamWriter.Flush();
		memoryStream.Position = 0L;
		return memoryStream;
	}

	private void Connect(IFormSubmitter submitter, StreamWriter stream)
	{
		foreach (FormDataSetEntry entry in _entries)
		{
			entry.Accept(submitter);
		}
		submitter.Serialize(stream);
	}

	private void ReplaceCharset(Encoding encoding)
	{
		for (int i = 0; i < _entries.Count; i++)
		{
			FormDataSetEntry formDataSetEntry = _entries[i];
			if (!string.IsNullOrEmpty(formDataSetEntry.Name) && formDataSetEntry.Name.Is("_charset_") && formDataSetEntry.Type.Isi(InputTypeNames.Hidden))
			{
				_entries[i] = new TextDataSetEntry(formDataSetEntry.Name, encoding.WebName, formDataSetEntry.Type);
			}
		}
	}

	private void FixPotentialBoundaryCollisions(Encoding encoding)
	{
		bool flag = false;
		do
		{
			for (int i = 0; i < _entries.Count; i++)
			{
				if (flag = _entries[i].Contains(_boundary, encoding))
				{
					_boundary = Guid.NewGuid().ToString();
					break;
				}
			}
		}
		while (flag);
	}

	public IEnumerator<string> GetEnumerator()
	{
		return _entries.Select((FormDataSetEntry m) => m.Name).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
