using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _23f_Halmaz_faval
{
	internal class Program
	{

		class Halmaz
		{
			public int Count;
			private Keresofa fa;

			public Halmaz()
			{
				this.Count = 0;
				this.fa = null;
			}

			public void Add(int elem)
			{
				if (this.Count==0)
				{
					this.fa = new Keresofa(elem);
					this.Count++;
				}
				else
				{
					bool ujelem = this.fa.Add(elem);
					if (ujelem)
					{
						this.Count++;
					}
				}
			}

			public void Remove(int elem)
			{
				if (this.Count >= 2 && elem == this.fa.gyökér)
				{
					if (this.fa.bal == null)
					{
						this.fa = this.fa.jobb;
					}
					else if (this.fa.jobb == null)
					{
						this.fa = this.fa.bal;
					}
				}
				else if (Count >= 2)
				{
					bool voltilyen = this.fa.Remove(elem);
					if (voltilyen)
					{
						Count--;
					}
				}
				else if (Count == 1) 
				{
					if (elem == this.fa.gyökér)
					{
						this.fa = null;
						Count--;
					}
				}
			}

			public override string ToString()
			{
				if (this.Count==0)
				{
					return "[]";
				}

				return "[ " + fa.ToString() + "]";
			}
			public string ToGraphviz()
			{
				if (this.fa == null)
					return "";
				return fa.ToGraphviz();
			}

			class Keresofa
			{
				public int gyökér { get; private set; }
				Keresofa szülő;
				public Keresofa bal { get; private set; }
				public Keresofa jobb { get; private set; }

				public Keresofa(int gyökér)
				{
					this.gyökér = gyökér;
					this.szülő = null;
					this.bal = null;
					this.jobb = null;
				}
				public Keresofa(int gyökér, Keresofa szülő, Keresofa bal, Keresofa jobb)
				{
					this.szülő = szülő;
					this.gyökér = gyökér;
					this.bal = bal;
					this.jobb = jobb;
				}

				public bool Add(int elem)
				{
					Keresofa hely = this.Helye(elem);
					if (hely.gyökér < elem)
					{
						hely.jobb = new Keresofa(elem, hely, null, null);
					}
					if (elem < hely.gyökér)
					{
						hely.bal = new Keresofa(elem, hely, null, null);
					}

					return !(hely.gyökér == elem);
				}

				private Keresofa Helye(int elem) // vagy megtalálja, és akkor az a fa, aminek ez a gyökere, vagy nem találja, és akkor az a részfa, aminek a gyereke lesz!
				{
					if (this.gyökér==elem)
						return this; // azért itt a helye, mert itt van az elem!

					if (this.gyökér < elem)
					{
						if (jobb != null)
						{
							return jobb.Helye(elem);
						}
						else
						{
							return this; // azért itt a helye, mert jobbra kellene legyen az elem, de jobbra már nincs semmi!
						}
					}
					else
					{
						if (bal != null)
						{
							return bal.Helye(elem);
						}
						else
						{
							return this;
						}
					}
				}

				private Keresofa Legkisebb_gyökerű_részfája()
				{
					if (this.bal == null)
					{
						return this;
					}
					return this.bal.Legkisebb_gyökerű_részfája();
				}

				private Keresofa Legnagyobb_gyökerű_részfája()
				{
					if (this.jobb == null)
					{
						return this;
					}
					return this.jobb.Legnagyobb_gyökerű_részfája();
				}

				private Keresofa Rákövetkezője()
				{
					if (this.jobb == null)
					{
						throw new Exception("Ennek az elemnek nincs jobb oldali gyermeke!");
					}
					return this.jobb.Legkisebb_gyökerű_részfája();
				}
				private Keresofa Megelőzője()
				{
					if (this.bal == null)
					{
						throw new Exception("Ennek az elemnek nincs bal oldali gyermeke!");
					}
					return this.bal.Legnagyobb_gyökerű_részfája();
				}

				/// <summary>
				/// Eltávolítja az elem értéket ha van, és nem csinál semmit, ha nincs ilyen érték. A visszaadott érték az, hogy történt-e valódi törlés!
				/// </summary>
				/// <param name="elem">mit kell eltávolítani</param>
				/// <returns>történt-e törlés</returns>
				public bool Remove(int elem)
				{
					Keresofa törlendő = Helye(elem);

					// 0. mi van, ha nincs ilyen elem?
					if (törlendő.gyökér != elem)
						return false;


					// 1. ha levelet törlünk ( nincs gyerek )
					if (törlendő.bal == null && törlendő.jobb == null)
					{
						if (törlendő == törlendő.szülő.bal) // ez egy balgyerek
						{
							törlendő.szülő.bal = null;
						}
						else // egy egy jobbgyerek
						{
							törlendő.szülő.jobb = null;
						}
					}

					// 2. ha olyat törlünk, ahol csak egy gyerek van
					else if (törlendő.bal == null)
					{
						if (törlendő == törlendő.szülő.jobb)
							törlendő.szülő.jobb = törlendő.jobb;
						else // egyébként a törlendő bal oldali gyerek lehetett
							törlendő.szülő.bal = törlendő.jobb;
					}
					else if (törlendő.jobb == null)
					{
						if (törlendő == törlendő.szülő.jobb)
							törlendő.szülő.jobb = törlendő.bal;
						else // egyébként a törlendő bal oldali gyerek lehetett
							törlendő.szülő.bal = törlendő.bal;
					}

					// 3. ha olyat törlünk, ahol két gyerek van.
					else
					{
						Keresofa rákövetkező = törlendő.Rákövetkezője();
						törlendő.gyökér = rákövetkező.gyökér;
						rákövetkező.Remove(rákövetkező.gyökér);
					}

					return true;
				}


				public override string ToString()
				{
					/// [ 37 40 42 50 60 ]
					string s = "";

					if (bal != null)
					{
						s += bal.ToString();
					}
					s += gyökér.ToString() + " ";
					if (jobb != null)
					{
						s += jobb.ToString();
					}

					//return "( " + s + ")" ;
					return s;
					/// [ 37  42 50  ] // 40 és 60 hiányzik.
				}

				public string ToGraphviz()
				{
					string s = "";

					// ha van balgyerek...
					if (bal != null)
						s += $"{this.gyökér} -> {bal.gyökér};\n" + bal.ToGraphviz();

					// ha van jobbgyerek...
					if (jobb != null)
						s += $"{this.gyökér} -> {jobb.gyökér};\n" + jobb.ToGraphviz();

					return s;
				}
			}
		}

		static void Main(string[] args)
		{
			Halmaz h = new Halmaz();

			/*
			 Halmaz.Add(42);
			 Halmaz.Add(37);
			 Halmaz.Add(60);
			 Halmaz.Add(40);
			 Halmaz.Add(50);
			 */
			h.Add(42); 
			h.Add(37); 
			h.Add(60); 
			h.Add(10); 
			h.Add(40); 
			h.Add(12); 
			h.Add(38);
			h.Add(41);
			h.Add(55);
			h.Add(39);



			Console.WriteLine(h);
			Console.WriteLine(h.ToGraphviz());

			// olyat szedünk ki, ami nincs
			//h.Remove(11);
			//Console.WriteLine(h);
			//Console.WriteLine(h.ToGraphviz());

			// levelet szedünk ki
			//h.Remove(12);
			//Console.WriteLine(h);
			//Console.WriteLine(h.ToGraphviz());

			// egygyerekes szülőt szedünk ki
			//h.Remove(10);
			//Console.WriteLine(h);
			//Console.WriteLine(h.ToGraphviz());
			//h.Remove(60);
			//Console.WriteLine(h);
			//Console.WriteLine(h.ToGraphviz());

			// kétgyerekes szülőt szedünk ki
			//h.Remove(37);
			//Console.WriteLine(h);
			//Console.WriteLine(h.ToGraphviz());


			h.Remove(39); Console.WriteLine("Törölve");
			h.Remove(42); Console.WriteLine("Törölve");
			h.Remove(37); Console.WriteLine("Törölve");
			h.Remove(38); Console.WriteLine("Törölve");
			h.Remove(12); Console.WriteLine("Törölve");
			h.Remove(60); Console.WriteLine("Törölve");
			h.Remove(10); Console.WriteLine("Törölve");
			h.Remove(40); Console.WriteLine("Törölve");
			h.Remove(55); Console.WriteLine("Törölve");
			h.Remove(41); Console.WriteLine("Törölve");

		}
	}
}
