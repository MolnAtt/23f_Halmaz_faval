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
				if (Count>0)
				{
					bool voltilyen = this.fa.Remove(elem);
					if (voltilyen)
					{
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

			class Keresofa
			{
				int gyökér;
				Keresofa szülő;
				Keresofa bal;
				Keresofa jobb;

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
						törlendő = null;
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
						Keresofa rákövetkező = törlendő.jobb.Rákövetkezője();
						törlendő.gyökér = rákövetkező.gyökér;
						rákövetkező.Remove(rákövetkező.gyökér);
						// óra végén írtuk! Teszteletlen!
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
			h.Add(40);
			h.Add(50);
			h.Add(50);
			h.Add(50);

			Console.WriteLine(h);


		}
	}
}
