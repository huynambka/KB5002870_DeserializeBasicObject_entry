using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;

namespace Microsoft.Web.Design;

public class TopLevelRegisterDirectiveCollection : RegisterDirectiveCollection
{
	private IDictionary _idxTagPrefixes;

	private ArrayList _htmlCollection;

	private RegisterDirectiveManager _manager;

	public TopLevelRegisterDirectiveCollection(RegisterDirectiveManager manager)
	{
		_manager = manager;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			Clear();
			_idxTagPrefixes = null;
			if (_htmlCollection != null)
			{
				_htmlCollection.Clear();
				_htmlCollection = null;
			}
		}
		base.Dispose(disposing);
	}

	private void EnsureTagPrefixesIDX()
	{
		if (_idxTagPrefixes == null)
		{
			_idxTagPrefixes = new HybridDictionary(4, caseInsensitive: true);
		}
	}

	public TagPrefixRegisterDirectiveCollection TagPrefixDirectives(string tagPrefix)
	{
		TagPrefixRegisterDirectiveCollection result = null;
		if (_idxTagPrefixes != null && tagPrefix != null && tagPrefix.Length > 0)
		{
			result = _idxTagPrefixes[tagPrefix] as TagPrefixRegisterDirectiveCollection;
		}
		return result;
	}

	public override void Clear()
	{
		try
		{
			base.Clear();
		}
		finally
		{
			if (_idxTagPrefixes != null)
			{
				IDictionaryEnumerator enumerator = _idxTagPrefixes.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (enumerator.Value is TagPrefixRegisterDirectiveCollection tagPrefixRegisterDirectiveCollection)
					{
						((IDisposable)tagPrefixRegisterDirectiveCollection).Dispose();
					}
				}
				_idxTagPrefixes.Clear();
			}
			if (_htmlCollection != null)
			{
				_htmlCollection.Clear();
				_htmlCollection = null;
			}
		}
	}

	public override void Add(RegisterDirective registerDirective)
	{
		base.Add(registerDirective);
		string tagPrefix = registerDirective.TagPrefix;
		if (tagPrefix != null && tagPrefix.Length > 0)
		{
			EnsureTagPrefixesIDX();
			TagPrefixRegisterDirectiveCollection tagPrefixRegisterDirectiveCollection = (TagPrefixRegisterDirectiveCollection)_idxTagPrefixes[tagPrefix];
			if (tagPrefixRegisterDirectiveCollection == null)
			{
				tagPrefixRegisterDirectiveCollection = new TagPrefixRegisterDirectiveCollection(tagPrefix, _manager);
				_idxTagPrefixes.Add(tagPrefix, tagPrefixRegisterDirectiveCollection);
			}
			tagPrefixRegisterDirectiveCollection.Add(registerDirective);
		}
		if (_htmlCollection != null)
		{
			_htmlCollection.Clear();
			_htmlCollection = null;
		}
	}

	public void Merge(RegisterDirectiveCollection registerDirectives, bool mergeUserControlDuplicates)
	{
		foreach (RegisterDirective registerDirective4 in registerDirectives)
		{
			bool flag = true;
			TagPrefixRegisterDirectiveCollection tagPrefixRegisterDirectiveCollection = TagPrefixDirectives(registerDirective4.TagPrefix);
			if (tagPrefixRegisterDirectiveCollection != null)
			{
				if (registerDirective4.IsCustomControl)
				{
					foreach (RegisterDirective item in tagPrefixRegisterDirectiveCollection)
					{
						if (item.IsCustomControl && item == registerDirective4)
						{
							flag = false;
							break;
						}
					}
				}
				else if (registerDirective4.IsUserControl && !mergeUserControlDuplicates)
				{
					foreach (RegisterDirective item2 in tagPrefixRegisterDirectiveCollection)
					{
						if (item2.IsUserControl && string.Compare(item2.TagName, registerDirective4.TagName, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
						{
							flag = false;
							break;
						}
					}
				}
			}
			if (flag)
			{
				Add(registerDirective4);
			}
		}
	}

	public void GetHtml(TextWriter sw, bool includeCodeAssembly, bool includeImplicit)
	{
		foreach (RegisterDirective directive in base.Directives)
		{
			if (!directive.IsImplicit || includeImplicit)
			{
				directive.GetHtml(sw, includeCodeAssembly);
				sw.Write("\r\n");
			}
		}
	}

	public ICollection GetHtmlCollection()
	{
		if (_htmlCollection == null)
		{
			_htmlCollection = new ArrayList(base.Directives.Count);
			foreach (RegisterDirective directive in base.Directives)
			{
				if (!directive.IsImplicit)
				{
					StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
					directive.GetHtml(stringWriter, includeCodeAssembly: false);
					_htmlCollection.Add(stringWriter.ToString());
				}
			}
		}
		return _htmlCollection;
	}

	public bool PersistHtml(TextWriter sw)
	{
		bool result = false;
		foreach (RegisterDirective directive in base.Directives)
		{
			if (directive.PersistHtml(sw))
			{
				result = true;
				sw.Write("\r\n");
			}
		}
		return result;
	}
}
