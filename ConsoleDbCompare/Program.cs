// See https://aka.ms/new-console-template for more information
using System;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace ConsoleDbCompare
{
	class Program
	{
		static async Task Main(string[] args)
		{
			// Cadenas de conexión reales
			string connStr1 = "Server=192.168.44.40;Database=VFondos_PRD;User Id=perla.v;Password=GgWsEU80yI#C!h;";
			string connStr2 = "Server=192.168.42.40;Database=VBolsa_PRD;User Id=perla.v;Password=3mieoi%5aiFZ4B;";
			 bool? todoSi = null;
			// Permitir fechas por parámetro o por consola
			DateTime fechaDesde, fechaHasta;
			bool ejecutarMovimientos = true;
			if (args.Length >= 1 && DateTime.TryParse(args[0], out fechaDesde))
			{
				if (args.Length >= 2 && DateTime.TryParse(args[1], out fechaHasta))
				{
					// Fechas obtenidas por parámetro
				}
				else
				{
					fechaHasta = fechaDesde;
				}
				if (args.Length >= 3)
				{
					bool.TryParse(args[2], out ejecutarMovimientos);
				}
			}
			else
			{
				Console.Write("Ingrese la fecha DESDE (yyyy-MM-dd): ");
				fechaDesde = DateTime.Parse(Console.ReadLine());
				Console.Write("Ingrese la fecha HASTA (yyyy-MM-dd, enter para igual a DESDE): ");
				var inputHasta = Console.ReadLine();
				if (string.IsNullOrWhiteSpace(inputHasta))
				{
					fechaHasta = fechaDesde;
				}
				else
				{
					fechaHasta = DateTime.Parse(inputHasta);
				}
				Console.Write("¿Ejecutar movimientos? (true/false, default true): ");
				var inputMov = Console.ReadLine();
				if (!string.IsNullOrWhiteSpace(inputMov))
				{
					bool.TryParse(inputMov, out ejecutarMovimientos);
				}
			}
			var equivalenciasContrapartidaBolsa = new Dictionary<string, (string bolsa, string estado)>
			{
				{"2000014", ("2000014", "CONTRAPARTIDA")},
				{"2000016", ("2000016", "CONTRAPARTIDA")},
				{"2000018", ("2000018", "CONTRAPARTIDA")},
				{"1046", ("1046", "ACDI")},
				{"1045", ("1045", "ACDI")},
				{"1067", ("1067", "FCI")},
				{"852", ("852", "FCI")},
			};
			// Tabla de equivalencias y estados según la lista proporcionada
			// Tabla de equivalencias extendida: Abreviatura1, Abreviatura2, Moneda
			var equivalenciasEstado = new Dictionary<string, (string bolsa, string estado, string moneda)>
			{
				// Fondos equivalencia (comitentes)
				{"2", ("2", "", "")},
				{"6", ("6", "", "")},
				{"10", ("10", "", "")},
				{"12", ("12", "", "")},
				{"1044", ("","NO EXISTE EN BOLSA", "")},
				{"1326", ("","NO EXISTE EN BOLSA", "")},
				{"1049", ("","NO EXISTE EN BOLSA", "")},
				{"14", ("14", "", "")},
				{"575",("2000575", "ANULADO", "")},
				{"1046", ("1046", "FCI", "")},
				{"1045", ("1045", "ACDI", "")},
				{"1059", ("1059", "ACDI", "")},
				{"1067", ("1067", "FCI", "")},
				{"1344", ("1344", "FCI", "")},
				{"1069", ("1069", "FCI", "")},
				{"1083", ("1083", "FCI", "")},
				{"1075",("1075", "FCI", "")},
				{"1068",("1068", "FCI", "")},
				{"1076",("1076", "FCI", "")},
				{"1074",("1074", "FCI", "")},
				{"1065",("1065", "FCI", "")},
				{"1066",("1066", "FCI", "")},
				{"1082",("1082", "FCI", "")},
				{"1295",("1295", "FCI", "")},
				{"1260",("1260", "FCI", "")},
				{"1089",("1089", "FCI", "")},
				{"1248",("1248", "ACDI", "")},
				{"4000001",("4000001", "ACDI", "")},
				{"907",("907", "ACDI", "")},
				{"852", ("852", "FCI", "")},
				{"1266",("1266","FCI","")},
				{"1343", ("1343", "FCI", "")},
				{"1325", ("1325", "FCI", "")},
				{"288", ("2000288", "ANULADO", "")},
				{"464", ("2000464", "ANULADO", "")},
				{"134", ("2000134", "ANULADO", "")},
				{"133", ("2000133", "ANULADO", "")},
				{"2000014", ("2000014", "CONTRAPARTIDA", "")},
				{"16", ("2000016", "", "")},
				{"18", ("3000", "", "")},
				{"3", ("4000", "", "")},
				{"1",("2003001", "", "")},
				{"78", ("78", "", "")},
				{"105", ("105", "", "")},
				{"128", ("128", "", "")},
				{"248", ("248", "", "")},
				{"686", ("686", "", "")},
				{"728", ("728", "", "")},
				{"1040", ("1040","FCI","")},
				{"826", ("826", "", "")},
				{"64", ("2000064", "", "")},
				{"887", ("887", "", "")},
				{"914", ("914", "", "")},
				{"60", ("2000060", "", "")},
				{"109", ("2000109", "", "")},
				{"817", ("2000817", "Anulado", "")},
				{"815", ("2000815", "Anulado", "")},
				{"483", ("2000483", "Anulado", "")},
				{"482", ("2000482", "ACDI", "")},
				{"4000002",("4000002", "ACDI", "")},
				{"804", ("2000804", "Anulado", "")},
				{"61", ("2000061", "Anulado", "")},
				{"522", ("2000522", "Anulado", "")},
				{"633", ("2000633", "Anulado", "")},
				{"734", ("2000734", "Anulado", "")},
				{"818", ("2000818", "Anulado", "")},
				{"819", ("2000819", "Anulado", "")},
				{"770", ("2000770", "Anulado", "")},
				{"771", ("2000771", "Anulado", "")},
				{"778", ("2000778", "Anulado", "")},
				{"779", ("2000779", "Anulado", "")},
				{"784", ("2000784", "Anulado", "")},
				{"788", ("2000788", "Anulado", "")},
				{"805", ("2000805", "Anulado", "")},
				{"807", ("2000807", "Anulado", "")},
				{"810", ("2000810", "Anulado", "")},
				{"811", ("2000811", "Anulado", "")},
				{"813", ("2000813", "Anulado", "")},
				{"814", ("2000814", "Anulado", "")},
				{"822", ("2000822", "Anulado", "")},
				{"835", ("2000835", "Anulado", "")},
				{"861", ("2000861", "Anulado", "")},
				{"864", ("2000864", "Anulado", "")},
				{"869", ("2000869", "Anulado", "")},
				{"909", ("2000909", "Anulado", "")},
				{"910", ("2000910", "Anulado", "")},
				{"911", ("2000911", "Anulado", "")},
				{"912", ("2000912", "Anulado", "")},
				{"947", ("2000947", "Anulado", "")},
				{"1004", ("2001004", "Anulado", "")},
				{"949", ("2000949", "Anulado", "")},
				{"1017", ("2001017", "Anulado", "")},
				{"1019", ("", "No Existe", "")},
				{"803", ("2000803", "Anulado", "")},
				{"1025", ("", "No Existe", "")},
				{"1024", ("", "No Existe", "")},
				{"950", ("2000950", "Anulado", "")},
				{"951", ("2000951", "Anulado", "")},
				{"3000009", ("3000009", "", "")},
				{"3000004", ("3000004", "", "")},
				{"MM.J109", ("3000028", "", "")},
				{"MM.J60", ("3000023", "", "")},
				{"MM.J483", ("2000483", "Anulado", "")},
				{"MM.J65", ("3000030", "", "")},
				{"983", ("", "No Existe", "")},
				{"GM.H267", ("3000032", "", "")},
				{"MM.J1037", ("3000020", "", "")},
				{"1037", ("3000020", "", "")},
				{"GM.H268", ("3000033", "", "")},
				{"MM.J1040", ("3000025", "", "")},
				{"GM.H269", ("3000034", "", "")},
				{"MM.J1041", ("3000026", "", "")},
				{"1041", ("3000026", "", "")},
				{"GM.H270", ("3000035", "", "")},
				{"MM.J1042", ("3000022", "", "")},
				{"1042", ("3000022", "", "")},
				{"GM.H271", ("3000036", "", "")},	
				{"3000023", ("3000023", "", "")},
				{"3000028", ("3000028", "", "")},
				{"3000030", ("", "", "")},
				// Equivalencias de fondos con moneda
				//{"5158", ("5158", "", "ARS")},
				//{"5159", ("5159", "", "ARS")},
				{"5160", ("5160", "", "ARS")},
				{"5168", ("5168", "", "ARS")},
				{"5171", ("5171", "", "ARS")},
				{"5172", ("5172", "", "ARS")},
				{"5173", ("5173", "", "ARS")},
				{"5180", ("5180", "", "ARS")},
				{"5214", ("5214", "", "USD")},
				{"5215", ("5215", "", "USD")},
				{"5216", ("5216", "", "USD")},
				{"5221", ("5221", "", "USD")},
				{"5181", ("5181", "", "ARS")},
				{"5182", ("5182", "", "ARS")},
				{"5183", ("5183", "", "ARS")},
				{"5184", ("5184", "", "ARS")},
				
				{"5194", ("5194", "", "ARS")},
				{"5195", ("5195", "", "ARS")},
				{"5196", ("5196", "", "ARS")},
				{"5203", ("5203", "", "ARS")},
				{"5213", ("5213", "", "ARS")},
				{"5204", ("5204", "", "ARS")},
				{"5205", ("5205", "", "ARS")},
				{"5206", ("5206", "", "ARS")},
				{"5207", ("5207", "", "ARS")},
				
				{"EQU.D", ("", "", "ARS")},
			};


			// Diccionario para llevar el contador de idOrigen por fecha
			var idOrigenCounters = new Dictionary<DateTime, int>();
			// Inicializar archivo de log (reiniciar en cada ejecución)
			string logDir = @"c:\temp\connc";
			if (!System.IO.Directory.Exists(logDir))
				System.IO.Directory.CreateDirectory(logDir);
			string logFile = System.IO.Path.Combine(logDir, "conci_log.txt");
			using (var logWriter = new System.IO.StreamWriter(logFile,true))
			{
				void Log(string msg)
				{
					logWriter.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {msg}");
					logWriter.Flush();
					Console.WriteLine(msg);
				}

				for (DateTime fecha = fechaDesde; fecha <= fechaHasta; fecha = fecha.AddDays(1))
				{
				Log($"\nComparando para la fecha: {fecha:yyyy-MM-dd}");
				string fechaStr = fecha.ToString("yyyyMMdd");
				string tpvcp = "'5158','5159','5160','5161','5162','5171','5172','5173','5174','5175'," +
							   "'5181','5182','5183','5184','5185','5194','5195','5196','5197','5198'," +
							   "'5204','5205','5206','5207','5208','5214','5215','5216','5217','5218'," +
                               "'5792','5793','5794','5795','5796','5798','5799','5800','5801','5802'," + 
				     		   "'5883','5884','5885','5886','5887','5164','5165','5166','5167','5176'," +
							   "'5177','5178','5179','5186','5187','5188','5189','5199','5200','5201'," +
							   "'5202','5209','5210','5211','5212','5219','5220'";

				string query1 =
					"DECLARE @Fecha DATE;\n" +
					$"SET @Fecha = '{fechaStr}';\n" +
					"SELECT  TPVALORESCP.CodCAFCI Abreviatura,	 " +
					"CUOTAPARTISTAS.NumCuotapartista, " +
					"replace(CUOTAPARTISTAS.Nombre, '| ' , '') Nombre, " +
					"VALORESCP.ValorCuotaparte, " +
					"SUM(LIQUIDACIONES.CantCuotapartes) Cantidad " +
					"FROM LIQUIDACIONES " +
					"inner join VALORESCP ON VALORESCP.CodTpValorCp = LIQUIDACIONES.CodTpValorCp  " +
						"and  VALORESCP.Fecha = @Fecha " +
					"INNER JOIN CUOTAPARTISTAS ON CUOTAPARTISTAS.CodCuotapartista = LIQUIDACIONES.CodCuotapartista " +
					"INNER JOIN TPVALORESCP ON TPVALORESCP.CodFondo = LIQUIDACIONES.CodFondo " +
					"    AND TPVALORESCP.CodTpValorCp = LIQUIDACIONES.CodTpValorCp " +
					"WHERE LIQUIDACIONES.EstaAnulado = 0 AND FechaConcertacion <= @Fecha " +
					$"  and   TPVALORESCP.CodCAFCI in ({tpvcp})  " +
					"GROUP BY TPVALORESCP.CodCAFCI, VALORESCP.ValorCuotaparte, " + 
					"CUOTAPARTISTAS.NumCuotapartista, CUOTAPARTISTAS.Nombre " +
					"ORDER BY CUOTAPARTISTAS.NumCuotapartista, TPVALORESCP.CodCAFCI ";

				string query2 =
				"DECLARE @Fecha DATE;\n" +
				$"SET @Fecha = '{fechaStr}';\n" +

				"WITH Movimientos AS ( " +

				// -------- CTASCORRIENTESFDO --------
				"SELECT " +
				"   FONDOS.CodInterfaz AS Abreviatura, " +
				"   COMITENTES.NumComitente, " +
				"   COMITENTES.Descripcion, " +
				"   COTIZACIONESFDO.Cotizacion, " +
				"   CTASCORRIENTESFDO.Cantidad " +
				"FROM CTASCORRIENTESFDO " +
				"INNER JOIN CTASCORRIENTES ON CTASCORRIENTES.CodCtaCorriente = CTASCORRIENTESFDO.CodCtaCorriente " +
				"INNER JOIN FONDOS ON FONDOS.CodFondo = CTASCORRIENTESFDO.CodFondo " +
				"LEFT JOIN COTIZACIONESFDO ON COTIZACIONESFDO.CodFondo = CTASCORRIENTESFDO.CodFondo " +
				"   AND COTIZACIONESFDO.Fecha = @Fecha AND COTIZACIONESFDO.EstaAnulado = 0 " +
				"INNER JOIN COMITENTES ON COMITENTES.CodComitente = CTASCORRIENTESFDO.CodComitenteRel " +
				"WHERE CTASCORRIENTES.FechaConcertacion <= @Fecha " +
				"  AND CTASCORRIENTES.EstaAnulado = 0  " +
				$" AND FONDOS.CodInterfaz IN ({tpvcp}) " +

				"UNION ALL " +

				// -------- CTASCORRIENTESFDOND --------
				"SELECT " +
				"   FONDOS.CodInterfaz AS Abreviatura, " +
				"   COMITENTES.NumComitente, " +
				"   COMITENTES.Descripcion, " +
				"   COTIZACIONESFDO.Cotizacion, " +
				"   CTASCORRIENTESFDOND.Cantidad " +
				"FROM CTASCORRIENTESFDOND " +
				"INNER JOIN CTASCORRIENTES ON CTASCORRIENTES.CodCtaCorriente = CTASCORRIENTESFDOND.CodCtaCorriente " +
				"INNER JOIN FONDOS ON FONDOS.CodFondo = CTASCORRIENTESFDOND.CodFondo " +
				"LEFT JOIN COTIZACIONESFDO ON COTIZACIONESFDO.CodFondo = CTASCORRIENTESFDOND.CodFondo " +
				"   AND COTIZACIONESFDO.Fecha = @Fecha AND COTIZACIONESFDO.EstaAnulado = 0 " +
				"INNER JOIN COMITENTES ON COMITENTES.CodComitente = CTASCORRIENTESFDOND.CodComitenteRel " +
				"WHERE CTASCORRIENTES.FechaConcertacion <= @Fecha " +
				"  AND CTASCORRIENTES.EstaAnulado = 0 " +
				$" AND FONDOS.CodInterfaz IN ({tpvcp}) " +

				") " +

				// -------- SUM FINAL --------
				"SELECT " +
				"   Abreviatura, " +
				"   NumComitente, " +
				"   Descripcion, " +
				"   Cotizacion, " +
				"   SUM(Cantidad) AS Cantidad " +
				"FROM Movimientos " +
				"GROUP BY Abreviatura, NumComitente, Descripcion, Cotizacion " +
				"ORDER BY NumComitente, Abreviatura;";



				var result1 = await GetQueryResult(connStr1, query1);
				if (result1 == null || result1.Count == 0)
				{
					Log($"Sin resultados en Fondos para la fecha {fecha:yyyy-MM-dd}, se omite.");
					continue;
				}
				var result2 = await GetQueryResult(connStr2, query2);

				// Cruce por fondo y cliente, ahora incluye ValorCuotaparte
				var fondosList = new List<(string fondo, string numCuotapartista, string nombre, decimal valorCuotaparte, decimal cantidad)>();
				foreach (var item in result1)
				{
					var partes = item.Split('|');
					if (partes.Length >= 5 && decimal.TryParse(partes[3], out var valorCuotaparte) && decimal.TryParse(partes[4], out var cantidad))
					{
						fondosList.Add((partes[0], partes[1], partes[2], valorCuotaparte, cantidad));
					}
				}

				// Bolsa: clave fondo+numcomitente, valor cantidad
				var bolsaDict = new List<(string fondo, string numComitente, string nombre, decimal cotizacion, decimal cantidad)>();
				foreach (var item in result2)
				{
					var partes = item.Split('|');
					if (partes.Length >= 5 &&  decimal.TryParse(partes[4], out var cantidad))
					{
						decimal.TryParse(partes[3], out var cotizacion);
						bolsaDict.Add((partes[0], partes[1], partes[2], cotizacion, cantidad));
					}
				}

				// Guardar diferencias en archivo CSV
				string dir = @"c:\temp\connc";
				if (!System.IO.Directory.Exists(dir))
					System.IO.Directory.CreateDirectory(dir);
				string fileName = System.IO.Path.Combine(dir, $"conci_{fecha:yyyyMMdd}.csv");

				using (var writer = new System.IO.StreamWriter(fileName, false))
				{
					writer.WriteLine("Abreviatura;NumCuotapartista;NumComitente;Nombre;ValorCuotaparte;CantidadFondos;CantidadBolsa;Diferencia;Estado;Observacion");

					foreach (var (fondo, numCuotapartista, nombre, valorCuotaparte, cantidadFondos) in fondosList)
					{
						string numBolsa = null;
						string estado = "";
						bool enEquivalencias = equivalenciasEstado.TryGetValue(numCuotapartista, out var map);
						Console.WriteLine($"Procesando fondo {fondo}, cuotapartista {numCuotapartista}, enEquivalencias={enEquivalencias}");
						//Log($"Procesando fondo {fondo}, cuotapartista {numCuotapartista}, enEquivalencias={enEquivalencias}");
						
						if (!enEquivalencias)
						{
							// Si no está en equivalencias, sumar 2,000,000
							decimal numF;
							if (decimal.TryParse(numCuotapartista, out numF))
							{
								numBolsa = (numF + 2000000).ToString();
								estado = "";
							}
							else
							{
								numBolsa = numCuotapartista;
								estado = "No Existe";
							}
						}
						else
						{
							numBolsa = map.bolsa;
							estado = map.estado;
							Console.WriteLine($"  Equivalencia encontrada: numBolsa={numBolsa}, estado={estado}");
							//Log($"  Equivalencia encontrada: numBolsa={numBolsa}, estado={estado}");
						}

						string claveBolsa = fondo + "|" + numBolsa;
						var itemBolsa = bolsaDict.Find(b => b.fondo + "|" + b.numComitente == claveBolsa);
						bool existeBolsa = itemBolsa.fondo != null;
						decimal cantidadBolsa = existeBolsa ? itemBolsa.cantidad : 0;

						if (cantidadFondos == 0 && cantidadBolsa == 0)
						{
							continue;
						}

						if (!string.IsNullOrEmpty(estado))
						{
							writer.WriteLine($"{fondo};{numCuotapartista};{numBolsa};{nombre};{valorCuotaparte};{cantidadFondos};{cantidadBolsa};{cantidadFondos};{estado};");
						}
						else if (!existeBolsa)
						{
							writer.WriteLine($"{fondo};{numCuotapartista};{numBolsa};{nombre};{valorCuotaparte};{cantidadFondos};0;{cantidadFondos};;No existe en bolsa");
						}
						else if (cantidadFondos != cantidadBolsa)
						{
							var diferencia = cantidadFondos - cantidadBolsa;
							writer.WriteLine($"{fondo};{numCuotapartista};{numBolsa};{nombre};{valorCuotaparte};{cantidadFondos};{cantidadBolsa};{diferencia};;");
						}
					}

					// Informar clientes que existen en Bolsa pero no en Fondos
					var clavesFondos = new HashSet<string>(fondosList.Select(f => {
						string numBolsaLocal;
						if (equivalenciasEstado.TryGetValue(f.numCuotapartista, out var mapLocal))
							numBolsaLocal = mapLocal.bolsa;
						else if (decimal.TryParse(f.numCuotapartista, out var numF))
							numBolsaLocal = (numF + 2000000).ToString();
						else
							numBolsaLocal = f.numCuotapartista;
						return f.fondo + "|" + numBolsaLocal;
					}));
					
					   foreach (var kvp in bolsaDict)
					   {
						   string clave = kvp.fondo + "|" + kvp.numComitente;
						   if (!clavesFondos.Contains(clave) && kvp.cantidad != 0)
						   {
							   string fondoBolsa = kvp.fondo;
							   string numComitente = kvp.numComitente;
							   // Si el comitente solo está en bolsa, buscarlo en equivalenciasContrapartidaBolsa
							   if (equivalenciasContrapartidaBolsa.ContainsKey(numComitente))
							   {
								   // Es contrapartida, marcarlo en la columna Observacion
								   writer.WriteLine($"{fondoBolsa};;{numComitente};;{kvp.cotizacion};{kvp.cantidad};{-kvp.cantidad};;CONTRAPARTIDA;");
							   }
							   else
							   {
								   // No es contrapartida, marcarlo como Solo en bolsa	
								   writer.WriteLine($"{fondoBolsa};;{numComitente};;{kvp.cotizacion};0;{kvp.cantidad};{-kvp.cantidad};;Solo en bolsa");
							   }
						   }
					   }
				}
				
				Log($"Archivo de diferencias generado: {fileName}");

				if (ejecutarMovimientos)
				{
					// Login HTTP POST y luego enviar diferencias a /insert-liquidacion-fci-lista
					string accessToken = null;
					try
					{
						using (var client = new System.Net.Http.HttpClient())
						{
							var loginUrl = "http://192.168.46.13:6003/api/v9/login";
							client.DefaultRequestHeaders.Add("api-version", "9");
							var loginObj = new {
								userName = "perla.v",
								password = "3mieoi%5aiFZ4B",
								clientId = ""
							};
							var payload = new System.Net.Http.StringContent(
								System.Text.Json.JsonSerializer.Serialize(loginObj),
								System.Text.Encoding.UTF8, "application/json");
							var response = await client.PostAsync(loginUrl, payload);
							if (response.IsSuccessStatusCode)
							{
								var respStr = await response.Content.ReadAsStringAsync();
								using var doc = System.Text.Json.JsonDocument.Parse(respStr);
								if (doc.RootElement.TryGetProperty("access_token", out var token))
								{
									accessToken = token.GetString();
									Log($"Login OK. access_token: {accessToken}");
								}
								else
									Log($"Login OK pero sin token. Respuesta: {respStr}");
							}
							else
							{
								Log($"Login fallido: {(int)response.StatusCode} - {response.ReasonPhrase}");
							}
						}
					}
					catch (Exception ex)
					{
						Log($"Error en login HTTP: {ex.Message}");
					}

					if (!string.IsNullOrEmpty(accessToken))
					{
						using (var client = new System.Net.Http.HttpClient())
						{
							client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
							client.DefaultRequestHeaders.Add("api-version", "9");
							var url = "http://192.168.46.13:6003/api/v9/insert-liquidacion-fci-lista";

							// Releer el archivo generado para enviar solo las diferencias
							var lineas = System.IO.File.ReadAllLines(fileName);
							// Procesar liquidaciones de a dos
							var liquidacionesBatch = new List<object>();
							for (int i = 1; i < lineas.Length; i++) // Saltar encabezado
							{
								var cols = lineas[i].Split(';');

								if (cols.Length < 9) {
									Console.WriteLine($"[LOG] Línea {i+1} ignorada: columnas insuficientes");
									continue;
								}
								if (!decimal.TryParse(cols[7], out var diferencia)) {
									Console.WriteLine($"[LOG] Línea {i+1} ignorada: diferencia inválida");
									continue;
								}
								if (diferencia == 0) {
									Console.WriteLine($"[LOG] Línea {i+1} ignorada: diferencia=0");
									continue;
								}
								string estado = cols[8];
								if (!string.IsNullOrWhiteSpace(estado)) {
									Console.WriteLine($"[LOG] Línea {i+1} ignorada: estado='{estado}'");
									continue; // Solo si estado vacío
								}

								string numComitente = cols[2];
								string abreviatura = cols[0];
								string fechaStrApi = fecha.ToString("yyyy-MM-dd");
								idOrigenCounters[fecha] = (int)(Random.Shared.NextInt64(0, 1_000_000_000_000));
								string idOrigen = Math.Abs(idOrigenCounters[fecha]).ToString("D12");
								string tpOperacionFdo = diferencia > 0 ? "SU" : "RE";
								decimal valorCuotaparte = 0;
								decimal.TryParse(cols[4], out valorCuotaparte);

								// ...existing code...
								string monedaBatch = "ARS";
								if (equivalenciasEstado.TryGetValue(abreviatura, out var mapEquivBatch) && 
								!string.IsNullOrWhiteSpace(mapEquivBatch.moneda))
									monedaBatch = mapEquivBatch.moneda;
								var liquidacionBatch = new {
									cuenta = numComitente,
									fondo = abreviatura,
									moneda = monedaBatch,
									fechaAcreditacion = fechaStrApi,
									fechaConcertacion = fechaStrApi,
									cantCuotapartes = Math.Abs(diferencia),
									tpCambioMovPais = 1,
									valorCuotaparte = valorCuotaparte,
									tpOperacionFdo = diferencia > 0 ? "SU" : "RE",
									esACDI = false,
									IDOrigen = idOrigen
								};

								liquidacionesBatch.Add(liquidacionBatch);

								// Cuando hay dos liquidaciones en el batch o es la última línea, enviar
								if (liquidacionesBatch.Count == 1 || i == lineas.Length - 1)
								{
									var reqObjBatch = new {
										CodAgenteDepo = 2,
										generarReciboDeCobro = false,
										generarComprobanteDePago = false,
										procesamientoSincrono = true,
										incluyeCreditos = false,
										validaPosicionMonSus = false,
										validaPosicionCantRes = false,
										liquidaCtaBancaria = true,
										liquidaciones = liquidacionesBatch.ToArray()
										
									};
									liquidacionesBatch.Clear();		
									string reqJsonBatch = System.Text.Json.JsonSerializer.Serialize(reqObjBatch, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
									Log($"[LOG] Request JSON para batch:\n{	reqJsonBatch}");

									if (todoSi == null)
									{
										Console.Write("¿Enviar estas liquidaciones? (y/n/a=todo sí): ");
										var confirm = Console.ReadLine();
										if (!string.IsNullOrWhiteSpace(confirm))
										{
											var resp = confirm.Trim().ToLower();
											if (resp == "a")
											{
												todoSi = true;
											}
											else if (resp == "y" || resp == "s")
											{
												todoSi = false;
											}
											else
											{
												Log($"[LOG] Batch cancelado por el usuario.");
												liquidacionesBatch.Clear();
												continue;
											}
										}
										else
										{
											Log($"[LOG] Batch cancelado por el usuario.");
											liquidacionesBatch.Clear();
											continue;
										}
									}
									if (todoSi == true || todoSi == false)
									{
										var reqPayload = new System.Net.Http.StringContent(
												reqJsonBatch,
											System.Text.Encoding.UTF8, "application/json");
										try
										{
											var resp = await client.PostAsync(url, reqPayload);
											var respText = await resp.Content.ReadAsStringAsync();
											Log($"[LOG] POST {url} (batch): {(int)resp.StatusCode} {resp.ReasonPhrase}\n{respText}");
											await Task.Delay(500); // Espera 500ms entre requests para debug
										}
										catch (Exception ex)
										{
											Log($"[LOG] Error POST {url} (batch): {ex.Message}");
										}
									}
									liquidacionesBatch.Clear();
								}
							}
								// ...existing code...
							}
						}
					}
				}
			}
		}

		static async Task<HashSet<string>> GetQueryResult(string connectionString, string query)
		{
			var results = new HashSet<string>();
			using (var conn = new SqlConnection(connectionString))
			{
				await conn.OpenAsync();
				using (var cmd = new SqlCommand(query, conn))
				using (var reader = await cmd.ExecuteReaderAsync())
				{
					while (await reader.ReadAsync())
					{
						var values = new string[reader.FieldCount];
						for (int i = 0; i < reader.FieldCount; i++)
						{
							values[i] = reader[i]?.ToString() ?? string.Empty;
						}
						results.Add(string.Join("|", values));
					}
				}
			}
			return results;
		}
	}
	
}

