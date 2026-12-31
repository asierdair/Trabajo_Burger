using System;
using System.Collections;
using System.Collections.Generic;

class App                                                                                                                                                                                                                                                                                                                                             
{                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               
    static void Main()                                      
 
    {
        #region variables
        //  Precios menu
        double priceMenuMatcha = 29.99;
        double priceMenuRedV = 34.99;
        double priceMenuLlave = 32.99;
        double priceMenuLotus = 19.99;
        double priceMenuBigN = 49.99;

        //  Precios  extras
        const double priceExtraPatatasTofu = 3.50;
        const double priceExtraLatte = 2.50;
        const double priceExtraSalsa = 0.80;
        const double suplementoDomicilio = 3.00;

        // Stock
        int stockMenuMacha = 10;
        int stockMenuRedV = 10;
        int stockMenuLlave = 10;
        int stockMenuLotus = 10;
        int stockMenuBigN = 10;
        int stockExtraPatatasTofu = 10;
        int stockExtraLatte = 10;
        int stockExtraSalsa = 10;

        // Nombre, Existen y Desctipcion de menus personalizados
        string nombreMenuPersonalizado1 = "", nombreMenuPersonalizado2 = "", nombreMenuPersonalizado3 = "", nombreMenuPersonalizado4 = "", nombreMenuPersonalizado5 = "";
        string descripcionMenuPersonalizado1 = "", descripcionMenuPersonalizado2 = "", descripcionMenuPersonalizado3 = "", descripcionMenuPersonalizado4 = "", descripcionMenuPersonalizado5 = "";
        bool existeMenuPersonalizado1 = false, existeMenuPersonalizado2 = false, existeMenuPersonalizado3 = false, existeMenuPersonalizado4 = false, existeMenuPersonalizado5 = false;

        // Arrays paralelos (la misma posición es el mismo producto)
        string[] nombresMenus = { "Menu Matcha", "Red Velvet", "Menu Llave acida", "Menu Lotus", "Menu Big N" };
        double[] preciosMenus = { priceMenuMatcha, priceMenuRedV, priceMenuLlave, priceMenuLotus, priceMenuBigN };
        int[] stockMenus = { stockMenuMacha, stockMenuRedV, stockMenuLlave, stockMenuLotus, stockMenuBigN };

        string[] nombresExtras = { "Patatas de tofu", "Bebida Café Latte", "Salsa Secreta Barrigitas" };
        double[] preciosExtras = { priceExtraPatatasTofu, priceExtraLatte, priceExtraSalsa };
        int[] stockExtras = { stockExtraPatatasTofu, stockExtraLatte, stockExtraSalsa };

        string[] nombresModalidades = { "Recoger en el establecimiento", "Para llevar", "A domicilio" };
        double[] suplementos = { 0, 0, suplementoDomicilio };

        string[] nombresPersonalizados = { nombreMenuPersonalizado1, nombreMenuPersonalizado2, nombreMenuPersonalizado3, nombreMenuPersonalizado4, nombreMenuPersonalizado5 };
        string[] descripciones = { descripcionMenuPersonalizado1, descripcionMenuPersonalizado2, descripcionMenuPersonalizado3, descripcionMenuPersonalizado4, descripcionMenuPersonalizado5 };
        bool[] existen = { existeMenuPersonalizado1, existeMenuPersonalizado2, existeMenuPersonalizado3, existeMenuPersonalizado4, existeMenuPersonalizado5 };

        int[] stockPersonalizados = { 10, 10, 10, 10, 10 };

        // Datos de los pedidos
        List<string> clientes = new List<string>();
        List<double> totales = new List<double>();
        Dictionary<int, string> justificantes = new Dictionary<int, string>();
        int[,] informe = new int[5, 3];

        // opciones menu
        int opcionMenuPrincipial;
        #endregion

        #region Menu Pricipal
        Console.WriteLine("Bienvenido a charca burger app");

        do
        {
            MostrarMenuPrincipal();
            opcionMenuPrincipial = LeerOpcion("Selecciona una opcion: ", 0, 5);

            switch (opcionMenuPrincipial)
            {
                case 1:
                    MirarMenu(nombresMenus, nombresPersonalizados, descripciones, existen);
                    break;
                case 2:
                    HacerPedido(nombresMenus, preciosMenus, stockMenus, nombresExtras, preciosExtras,
                        stockExtras, nombresModalidades, suplementos, clientes, totales, justificantes, informe);
                    break;
                case 3:
                    CrearMenus(nombresPersonalizados, descripciones, existen);
                    break;
                case 4:
                    GestionStock(stockMenus, stockExtras, stockPersonalizados, nombresPersonalizados, existen);
                    break;
                case 5:
                    Estadisticas(clientes, totales);
                    break;
                case 0:
                    Console.WriteLine("¡Hasta luego! Gracias por usar charca burger app.");
                    break;
                default:
                    Console.WriteLine("Esta opción todavía está pendiente.");
                    break;
            }
        } while (opcionMenuPrincipial != 0);
        #endregion
    }

    #region Lectura de datos
    static string LeerTexto(string mensaje)
    {
        Console.Write(mensaje);
        return Console.ReadLine()!.Trim();
    }

    static string LeerTextoObligatorio(string mensaje)
    {
        string texto = LeerTexto(mensaje);
        while (texto == "")
        {
            Console.WriteLine("Este dato es obligatorio.");
            texto = LeerTexto(mensaje);
        }
        return texto;
    }

    static int LeerOpcion(string mensaje, int minimo, int maximo)
    {
        int opcion = int.Parse(LeerTextoObligatorio(mensaje));
        while (opcion < minimo || opcion > maximo)
        {
            Console.WriteLine("Opción no válida");
            opcion = int.Parse(LeerTextoObligatorio(mensaje));
        }
        return opcion;
    }

    static void MostrarMenuPrincipal()
    {
        Console.WriteLine("\n========Elige una opción==========");
        Console.WriteLine("1 - Mirar Menú");
        Console.WriteLine("2 - Hacer un pedido");
        Console.WriteLine("3 - Crear Menú");
        Console.WriteLine("4 - Gestionar Stock");
        Console.WriteLine("5 - Estadísticas");
        Console.WriteLine("0 - Salir");
    }

    static void MostrarCatalogo(string[] nombres, double[] precios)
    {
        for (int i = 0; i < nombres.Length; i++)
        {
            Console.WriteLine($"{i + 1} - {nombres[i]} = {precios[i]:F2}€");
        }
    }
    #endregion

    #region 1 - Mirar Menú
    static void MirarMenu(string[] nombresMenus, string[] nombresPersonalizados,
        string[] descripciones, bool[] existen)
    {
        int opcionVerCarta;
        do
        {
            Console.WriteLine("\n======= Carta =======");
            for (int i = 0; i < nombresMenus.Length; i++)
            {
                Console.WriteLine($"{i + 1} - {nombresMenus[i]}");
            }
            for (int i = 0; i < existen.Length; i++)
            {
                if (existen[i])
                {
                    Console.WriteLine($"{i + 6} - {nombresPersonalizados[i]}");
                }
            }
            Console.WriteLine("0 - Volver");

            opcionVerCarta = LeerOpcion("Selecciona una opcion: ", 0, 10);

            if (opcionVerCarta >= 1 && opcionVerCarta <= 5)
            {
                Console.WriteLine(nombresMenus[opcionVerCarta - 1]);
            }
            else if (opcionVerCarta >= 6 && existen[opcionVerCarta - 6])
            {
                Console.WriteLine($"{nombresPersonalizados[opcionVerCarta - 6]}: {descripciones[opcionVerCarta - 6]}");
            }
            else if (opcionVerCarta != 0)
            {
                Console.WriteLine("Opción no existente");
            }
        } while (opcionVerCarta != 0);
    }
    #endregion

    #region 2 - Hacer pedido
    static void HacerPedido(string[] nombresMenus, double[] preciosMenus, int[] stockMenus,
        string[] nombresExtras, double[] preciosExtras, int[] stockExtras,
        string[] nombresModalidades, double[] suplementos,
        List<string> clientes, List<double> totales, Dictionary<int, string> justificantes, int[,] informe)
    {
        string nombreCliente = LeerTextoObligatorio("Nombre del cliente: ");

        Console.WriteLine("\n======= Lista pedidos =======");
        MostrarCatalogo(nombresMenus, preciosMenus);
        int menu = LeerOpcion("Elige un menú: ", 1, 5) - 1;
        if (stockMenus[menu] <= 0)
        {
            Console.WriteLine("No hay stock de ese menú.");
            return;
        }
        int cantidad = LeerOpcion($"¿Cuántas unidades? (máximo {stockMenus[menu]}): ", 1, stockMenus[menu]);
        double priceTotal = preciosMenus[menu] * cantidad;

        ArrayList extrasElegidos = ElegirExtras(nombresExtras, preciosExtras, stockExtras, priceTotal);
        double priceTotalExtras = SumarExtras(extrasElegidos, preciosExtras);

        Console.WriteLine("\n======= Modalidad del pedido =======");
        MostrarCatalogo(nombresModalidades, suplementos);
        int modalidad = LeerOpcion("Elige una opción: ", 1, 3) - 1;
        string direccionCliente = "";
        if (modalidad == 2)
        {
            direccionCliente = LeerTextoObligatorio("Dirección de entrega: ");
        }

        string cupon = LeerTexto("¿Tienes cupón? (Enter para omitir): ");
        double descuento = CalcularDescuento(priceTotal + priceTotalExtras, cupon);
        double totalAPagar = Math.Round(priceTotal + priceTotalExtras - descuento + suplementos[modalidad], 2);

        string ticket = $"\n{cantidad} x {nombresMenus[menu]} = {priceTotal:F2}€\nExtras:\n";
        foreach (int i in extrasElegidos)
        {
            ticket += $"  {nombresExtras[i]} ({preciosExtras[i]:F2}€)\n";
        }
        ticket += $"Descuento: -{descuento:F2}€\nSuplemento: {suplementos[modalidad]:F2}€\n";
        ticket += $"TOTAL A PAGAR: {totalAPagar:F2}€";
        Console.WriteLine(ticket);

        if (LeerOpcion("1 - Confirmar, 2 - Cancelar: ", 1, 2) == 2)
        {
            return;
        }

        int opcionPago = LeerOpcion("Forma de pago (1 - Efectivo, 2 - Tarjeta): ", 1, 2);
        double entregado = totalAPagar;
        if (opcionPago == 1)
        {
            entregado = ValidarPago(totalAPagar);
        }
        double cambio = Math.Round(entregado - totalAPagar, 2);

        // Guardar el pedido
        int numeroOperacion = totales.Count + 1;
        string justificante = PrepararJustificante(numeroOperacion, nombreCliente, nombresModalidades[modalidad],
            direccionCliente, ticket, entregado, cambio);
        clientes.Add(nombreCliente);
        totales.Add(totalAPagar);
        justificantes.Add(numeroOperacion, justificante);
        informe[menu, modalidad]++;
        stockMenus[menu] -= cantidad;
        foreach (int i in extrasElegidos)
        {
            stockExtras[i]--;
        }

        Console.WriteLine(justificante);
    }

    static ArrayList ElegirExtras(string[] nombres, double[] precios, int[] stock, double priceTotal)
    {
        ArrayList extrasElegidos = new ArrayList();
        int opcion;
        do
        {
            Console.WriteLine("\n======= Extras =======");
            MostrarCatalogo(nombres, precios);
            Console.WriteLine("0 - Continuar");
            opcion = LeerOpcion("Elige un extra para añadirlo o quitarlo: ", 0, 3);
            if (opcion != 0)
            {
                int i = opcion - 1;
                if (extrasElegidos.Contains(i))
                {
                    extrasElegidos.Remove(i);
                }
                else if (stock[i] > 0)
                {
                    extrasElegidos.Add(i);
                }
                else
                {
                    Console.WriteLine($"No hay stock de {nombres[i]}");
                }
                double provisional = priceTotal + SumarExtras(extrasElegidos, precios);
                Console.WriteLine($"Extras: {extrasElegidos.Count}. Total provisional: {provisional:F2}€");
            }
        } while (opcion != 0);
        return extrasElegidos;
    }

    static double SumarExtras(ArrayList extrasElegidos, double[] precios)
    {
        double suma = 0;
        foreach (int i in extrasElegidos)
        {
            suma += precios[i];
        }
        return suma;
    }

    static double CalcularDescuento(double subtotal, string cupon)
    {
        const string cuponValido = "Mikel2026";
        const double porcentajeDescuento = 0.26;
        if (cupon.Equals(cuponValido, StringComparison.OrdinalIgnoreCase))
        {
            return Math.Round(subtotal * porcentajeDescuento, 2);
        }
        if (cupon != "")
        {
            Console.WriteLine("Cupón no válido");
        }
        return 0;
    }

    static double ValidarPago(double totalAPagar)
    {
        double efectivo = double.Parse(LeerTextoObligatorio("Cantidad entregada por el cliente: "));
        while (efectivo < totalAPagar)
        {
            Console.WriteLine($"Cantidad insuficiente. Faltan {totalAPagar - efectivo:F2}€");
            efectivo = double.Parse(LeerTextoObligatorio("Cantidad entregada por el cliente: "));
        }
        return efectivo;
    }

    static string PrepararJustificante(int numero, string cliente, string modalidad, string direccion,
        string ticket, double entregado, double cambio)
    {
        string texto = "\n============ TICKET DE COMPRA ============\n";
        texto += $"Operación nº: {numero}\nCliente: {cliente}\nModalidad: {modalidad}\n";
        if (direccion != "")
        {
            texto += $"Dirección: {direccion}\n";
        }
        texto += ticket;
        texto += $"\nEntregado: {entregado:F2}€\nCambio a devolver: {cambio:F2}€";
        return texto;
    }
    #endregion

    #region 3 - Crear menus
    static void CrearMenus(string[] nombresPersonalizados, string[] descripciones, bool[] existen)
    {
        int opcionMenuPersonalizado;
        do
        {
            Console.WriteLine("\n======= Creacion de Menus =======");
            Console.WriteLine("1 - Crear nuevo menu");
            Console.WriteLine("2 - Eliminar menu");
            Console.WriteLine("3 - Editar menu (nombre e ingredientes)");
            Console.WriteLine("0 - Volver");
            opcionMenuPersonalizado = LeerOpcion("Elige una opción: ", 0, 3);

            if (opcionMenuPersonalizado != 0)
            {
                int i = ElegirHueco(nombresPersonalizados, existen);

                if (opcionMenuPersonalizado == 1 && existen[i])
                {
                    Console.WriteLine($"Ya existe el menu: {nombresPersonalizados[i]}");
                }
                else if (opcionMenuPersonalizado != 1 && !existen[i])
                {
                    Console.WriteLine($"El menu {i + 1} no existe");
                }
                else if (opcionMenuPersonalizado == 2)
                {
                    EliminarMenu(i, nombresPersonalizados, descripciones, existen);
                }
                else
                {
                    GuardarMenu(i, nombresPersonalizados, descripciones, existen);
                }
            }
        } while (opcionMenuPersonalizado != 0);
    }

    static int ElegirHueco(string[] nombresPersonalizados, bool[] existen)
    {
        for (int i = 0; i < existen.Length; i++)
        {
            if (existen[i])
            {
                Console.WriteLine($"{i + 1} - {nombresPersonalizados[i]}");
            }
            else
            {
                Console.WriteLine($"{i + 1} - Menu personalizado {i + 1} (libre)");
            }
        }
        return LeerOpcion("Elige una opción: ", 1, existen.Length) - 1;
    }

    // Sirve para crear y para editar
    static void GuardarMenu(int i, string[] nombresPersonalizados, string[] descripciones, bool[] existen)
    {
        if (existen[i])
        {
            Console.WriteLine($"Ingredientes actuales: {descripciones[i]}");
        }
        nombresPersonalizados[i] = LeerTextoObligatorio("Nombre del menu: ");
        descripciones[i] = LeerTextoObligatorio("Describe los ingredientes: ");
        existen[i] = true;
        Console.WriteLine("Menu guardado correctamente");
    }

    static void EliminarMenu(int i, string[] nombresPersonalizados, string[] descripciones, bool[] existen)
    {
        nombresPersonalizados[i] = "";
        descripciones[i] = "";
        existen[i] = false;
        Console.WriteLine("Menu eliminado correctamente");
    }
    #endregion

    #region 4 - Gestion stock
    static void GestionStock(int[] stockMenus, int[] stockExtras, int[] stockPersonalizados,
        string[] nombresPersonalizados, bool[] existen)
    {
        int opcionStock;
        int opcionStockMenu;
        int stockMenuMacha;
        int stockMenuRedV;
        int stockMenuLlave;
        int stockMenuLotus;
        int stockMenuBigN;
        int stockExtraPatatasTofu;
        int stockExtraLatte;
        int stockExtraSalsa;
        int stockMenuPersonalizado1 = stockPersonalizados[0];
        string nombreMenuPersonalizado1;
        bool existeMenuPersonalizado1;
        int stockMenuPersonalizado2 = stockPersonalizados[1];
        string nombreMenuPersonalizado2;
        bool existeMenuPersonalizado2;
        int stockMenuPersonalizado3 = stockPersonalizados[2];
        string nombreMenuPersonalizado3;
        bool existeMenuPersonalizado3;
        int stockMenuPersonalizado4 = stockPersonalizados[3];
        string nombreMenuPersonalizado4;
        bool existeMenuPersonalizado4;
        int stockMenuPersonalizado5 = stockPersonalizados[4];
        string nombreMenuPersonalizado5;
        bool existeMenuPersonalizado5;

        // Pasar los datos de los arrays a las variables originales
        stockMenuMacha = stockMenus[0];
        stockMenuRedV = stockMenus[1];
        stockMenuLlave = stockMenus[2];
        stockMenuLotus = stockMenus[3];
        stockMenuBigN = stockMenus[4];
        stockExtraPatatasTofu = stockExtras[0];
        stockExtraLatte = stockExtras[1];
        stockExtraSalsa = stockExtras[2];
        existeMenuPersonalizado1 = existen[0];
        nombreMenuPersonalizado1 = nombresPersonalizados[0];
        existeMenuPersonalizado2 = existen[1];
        nombreMenuPersonalizado2 = nombresPersonalizados[1];
        existeMenuPersonalizado3 = existen[2];
        nombreMenuPersonalizado3 = nombresPersonalizados[2];
        existeMenuPersonalizado4 = existen[3];
        nombreMenuPersonalizado4 = nombresPersonalizados[3];
        existeMenuPersonalizado5 = existen[4];
        nombreMenuPersonalizado5 = nombresPersonalizados[4];

        // Gestionar stock 
        do
        {
            Console.WriteLine("");
            Console.WriteLine("====================");
            Console.WriteLine("Stock menus");
            Console.WriteLine("====================");
            Console.WriteLine($"1 - Menu Matcha ---{stockMenuMacha} Restantes");
            Console.WriteLine($"2 - Menu Red Velvet ---{stockMenuRedV} Restantes");
            Console.WriteLine($"3 - Menu Lotus ---{stockMenuLotus} Restantes");
            Console.WriteLine($"4 - Menu Llave Acida ---{stockMenuLlave} Restantes");
            Console.WriteLine($"5 - Menu Big N ---{stockMenuBigN} Restantes");
            if (existeMenuPersonalizado1) Console.WriteLine($"6 - {nombreMenuPersonalizado1} ---{stockMenuPersonalizado1} Restantes");
            if (existeMenuPersonalizado2) Console.WriteLine($"7 - {nombreMenuPersonalizado2} ---{stockMenuPersonalizado2} Restantes");
            if (existeMenuPersonalizado3) Console.WriteLine($"8 - {nombreMenuPersonalizado3} ---{stockMenuPersonalizado3} Restantes");
            if (existeMenuPersonalizado4) Console.WriteLine($"9 - {nombreMenuPersonalizado4} ---{stockMenuPersonalizado4} Restantes");
            if (existeMenuPersonalizado5) Console.WriteLine($"10 - {nombreMenuPersonalizado5} ---{stockMenuPersonalizado5} Restantes");
            Console.WriteLine($"11 - Patatas de tofu ---{stockExtraPatatasTofu} Restantes");
            Console.WriteLine($"12 - Bebida Café Latte ---{stockExtraLatte} Restantes");
            Console.WriteLine($"13 - Salsa Secreta Barrigitas ---{stockExtraSalsa} Restantes");
            Console.WriteLine("0 - Volver");

            Console.Write("Selecciona una opcion: ");
            opcionStock = int.Parse(Console.ReadLine()!);

            bool opcionStockDisponible = opcionStock >= 1 && opcionStock <= 5;
            if (opcionStock == 6) opcionStockDisponible = existeMenuPersonalizado1;
            if (opcionStock == 7) opcionStockDisponible = existeMenuPersonalizado2;
            if (opcionStock == 8) opcionStockDisponible = existeMenuPersonalizado3;
            if (opcionStock == 9) opcionStockDisponible = existeMenuPersonalizado4;
            if (opcionStock == 10) opcionStockDisponible = existeMenuPersonalizado5;
            if (opcionStock >= 11 && opcionStock <= 13) opcionStockDisponible = true;

            if (opcionStockDisponible)
            {
                switch (opcionStock)
                {
                    case 1:
                        Console.WriteLine("====================");
                        Console.WriteLine("Gestion de stock Menu Matcha");
                        Console.WriteLine("====================");
                        Console.WriteLine("1 - Agregar");
                        Console.WriteLine("2 - Restar");
                        Console.WriteLine("0 - Volver");

                        Console.Write("Selecciona una opcion: ");
                        opcionStockMenu = int.Parse(Console.ReadLine()!);

                        if (opcionStockMenu == 1)
                        {
                            Console.Write("Selecciona una cantidad a agregar: ");
                            stockMenuMacha += int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad agregada correctamente");
                        }
                        else if (opcionStockMenu == 2)
                        {
                            Console.Write("Selecciona una cantidad a restar: ");
                            stockMenuMacha -= int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad restada correctamente");
                        }
                        break;

                    case 2:
                        Console.WriteLine("====================");
                        Console.WriteLine("Gestion de stock Menu Red Velvet");
                        Console.WriteLine("====================");
                        Console.WriteLine("1 - Agregar");
                        Console.WriteLine("2 - Restar");
                        Console.WriteLine("0 - Volver");

                        Console.Write("Selecciona una opcion: ");
                        opcionStockMenu = int.Parse(Console.ReadLine()!);

                        if (opcionStockMenu == 1)
                        {
                            Console.Write("Selecciona una cantidad a agregar: ");
                            stockMenuRedV += int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad agregada correctamente");
                        }
                        else if (opcionStockMenu == 2)
                        {
                            Console.Write("Selecciona una cantidad a restar: ");
                            stockMenuRedV -= int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad restada correctamente");
                        }
                        break;

                    case 3:
                        Console.WriteLine("====================");
                        Console.WriteLine("Gestion de stock Menu Lotus");
                        Console.WriteLine("====================");
                        Console.WriteLine("1 - Agregar");
                        Console.WriteLine("2 - Restar");
                        Console.WriteLine("0 - Volver");

                        Console.Write("Selecciona una opcion: ");
                        opcionStockMenu = int.Parse(Console.ReadLine()!);

                        if (opcionStockMenu == 1)
                        {
                            Console.Write("Selecciona una cantidad a agregar: ");
                            stockMenuLotus += int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad agregada correctamente");
                        }
                        else if (opcionStockMenu == 2)
                        {
                            Console.Write("Selecciona una cantidad a restar: ");
                            stockMenuLotus -= int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad restada correctamente");
                        }
                        break;

                    case 4:
                        Console.WriteLine("====================");
                        Console.WriteLine("Gestion de stock Menu Llave Acida");
                        Console.WriteLine("====================");
                        Console.WriteLine("1 - Agregar");
                        Console.WriteLine("2 - Restar");
                        Console.WriteLine("0 - Volver");

                        Console.Write("Selecciona una opcion: ");
                        opcionStockMenu = int.Parse(Console.ReadLine()!);

                        if (opcionStockMenu == 1)
                        {
                            Console.Write("Selecciona una cantidad a agregar: ");
                            stockMenuLlave += int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad agregada correctamente");
                        }
                        else if (opcionStockMenu == 2)
                        {
                            Console.Write("Selecciona una cantidad a restar: ");
                            stockMenuLlave -= int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad restada correctamente");
                        }
                        break;

                    case 5:
                        Console.WriteLine("====================");
                        Console.WriteLine("Gestion de stock Menu Big N");
                        Console.WriteLine("====================");
                        Console.WriteLine("1 - Agregar");
                        Console.WriteLine("2 - Restar");
                        Console.WriteLine("0 - Volver");

                        Console.Write("Selecciona una opcion: ");
                        opcionStockMenu = int.Parse(Console.ReadLine()!);

                        if (opcionStockMenu == 1)
                        {
                            Console.Write("Selecciona una cantidad a agregar: ");
                            stockMenuBigN += int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad agregada correctamente");
                        }
                        else if (opcionStockMenu == 2)
                        {
                            Console.Write("Selecciona una cantidad a restar: ");
                            stockMenuBigN -= int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad restada correctamente");
                        }
                        break;

                    case 6:
                        Console.WriteLine("====================");
                        Console.WriteLine($"Gestion de stock Menu {nombreMenuPersonalizado1}");
                        Console.WriteLine("====================");
                        Console.WriteLine("1 - Agregar");
                        Console.WriteLine("2 - Restar");
                        Console.WriteLine("0 - Volver");

                        Console.Write("Selecciona una opcion: ");
                        opcionStockMenu = int.Parse(Console.ReadLine()!);

                        if (opcionStockMenu == 1)
                        {
                            Console.Write("Selecciona una cantidad a agregar: ");
                            stockMenuPersonalizado1 += int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad agregada correctamente");
                        }
                        else if (opcionStockMenu == 2)
                        {
                            Console.Write("Selecciona una cantidad a restar: ");
                            stockMenuPersonalizado1 -= int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad restada correctamente");
                        }
                        break;

                    case 7:
                        Console.WriteLine("====================");
                        Console.WriteLine($"Gestion de stock Menu {nombreMenuPersonalizado2}");
                        Console.WriteLine("====================");
                        Console.WriteLine("1 - Agregar");
                        Console.WriteLine("2 - Restar");
                        Console.WriteLine("0 - Volver");

                        Console.Write("Selecciona una opcion: ");
                        opcionStockMenu = int.Parse(Console.ReadLine()!);

                        if (opcionStockMenu == 1)
                        {
                            Console.Write("Selecciona una cantidad a agregar: ");
                            stockMenuPersonalizado2 += int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad agregada correctamente");
                        }
                        else if (opcionStockMenu == 2)
                        {
                            Console.Write("Selecciona una cantidad a restar: ");
                            stockMenuPersonalizado2 -= int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad restada correctamente");
                        }
                        break;

                    case 8:
                        Console.WriteLine("====================");
                        Console.WriteLine($"Gestion de stock Menu {nombreMenuPersonalizado3}");
                        Console.WriteLine("====================");
                        Console.WriteLine("1 - Agregar");
                        Console.WriteLine("2 - Restar");
                        Console.WriteLine("0 - Volver");

                        Console.Write("Selecciona una opcion: ");
                        opcionStockMenu = int.Parse(Console.ReadLine()!);

                        if (opcionStockMenu == 1)
                        {
                            Console.Write("Selecciona una cantidad a agregar: ");
                            stockMenuPersonalizado3 += int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad agregada correctamente");
                        }
                        else if (opcionStockMenu == 2)
                        {
                            Console.Write("Selecciona una cantidad a restar: ");
                            stockMenuPersonalizado3 -= int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad restada correctamente");
                        }
                        break;

                    case 9:
                        Console.WriteLine("====================");
                        Console.WriteLine($"Gestion de stock Menu {nombreMenuPersonalizado4}");
                        Console.WriteLine("====================");
                        Console.WriteLine("1 - Agregar");
                        Console.WriteLine("2 - Restar");
                        Console.WriteLine("0 - Volver");

                        Console.Write("Selecciona una opcion: ");
                        opcionStockMenu = int.Parse(Console.ReadLine()!);

                        if (opcionStockMenu == 1)
                        {
                            Console.Write("Selecciona una cantidad a agregar: ");
                            stockMenuPersonalizado4 += int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad agregada correctamente");
                        }
                        else if (opcionStockMenu == 2)
                        {
                            Console.Write("Selecciona una cantidad a restar: ");
                            stockMenuPersonalizado4 -= int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad restada correctamente");
                        }
                        break;

                    case 10:
                        Console.WriteLine("====================");
                        Console.WriteLine($"Gestion de stock Menu {nombreMenuPersonalizado5}");
                        Console.WriteLine("====================");
                        Console.WriteLine("1 - Agregar");
                        Console.WriteLine("2 - Restar");
                        Console.WriteLine("0 - Volver");

                        Console.Write("Selecciona una opcion: ");
                        opcionStockMenu = int.Parse(Console.ReadLine()!);

                        if (opcionStockMenu == 1)
                        {
                            Console.Write("Selecciona una cantidad a agregar: ");
                            stockMenuPersonalizado5 += int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad agregada correctamente");
                        }
                        else if (opcionStockMenu == 2)
                        {
                            Console.Write("Selecciona una cantidad a restar: ");
                            stockMenuPersonalizado5 -= int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad restada correctamente");
                        }
                        break;

                    case 11:
                        Console.WriteLine("====================");
                        Console.WriteLine("Gestion de stock Patatas de tofu");
                        Console.WriteLine("====================");
                        Console.WriteLine("1 - Agregar");
                        Console.WriteLine("2 - Restar");
                        Console.WriteLine("0 - Volver");

                        Console.Write("Selecciona una opcion: ");
                        opcionStockMenu = int.Parse(Console.ReadLine()!);

                        if (opcionStockMenu == 1)
                        {
                            Console.Write("Selecciona una cantidad a agregar: ");
                            stockExtraPatatasTofu += int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad agregada correctamente");
                        }
                        else if (opcionStockMenu == 2)
                        {
                            Console.Write("Selecciona una cantidad a restar: ");
                            stockExtraPatatasTofu -= int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad restada correctamente");
                        }
                        break;

                    case 12:
                        Console.WriteLine("====================");
                        Console.WriteLine("Gestion de stock Bebida Café Latte");
                        Console.WriteLine("====================");
                        Console.WriteLine("1 - Agregar");
                        Console.WriteLine("2 - Restar");
                        Console.WriteLine("0 - Volver");

                        Console.Write("Selecciona una opcion: ");
                        opcionStockMenu = int.Parse(Console.ReadLine()!);

                        if (opcionStockMenu == 1)
                        {
                            Console.Write("Selecciona una cantidad a agregar: ");
                            stockExtraLatte += int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad agregada correctamente");
                        }
                        else if (opcionStockMenu == 2)
                        {
                            Console.Write("Selecciona una cantidad a restar: ");
                            stockExtraLatte -= int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad restada correctamente");
                        }
                        break;

                    case 13:
                        Console.WriteLine("====================");
                        Console.WriteLine("Gestion de stock Salsa Secreta Barrigitas");
                        Console.WriteLine("====================");
                        Console.WriteLine("1 - Agregar");
                        Console.WriteLine("2 - Restar");
                        Console.WriteLine("0 - Volver");

                        Console.Write("Selecciona una opcion: ");
                        opcionStockMenu = int.Parse(Console.ReadLine()!);

                        if (opcionStockMenu == 1)
                        {
                            Console.Write("Selecciona una cantidad a agregar: ");
                            stockExtraSalsa += int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad agregada correctamente");
                        }
                        else if (opcionStockMenu == 2)
                        {
                            Console.Write("Selecciona una cantidad a restar: ");
                            stockExtraSalsa -= int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Cantidad restada correctamente");
                        }
                        break;
                }
            }
            else if (opcionStock != 0)
            {
                Console.WriteLine("Opción no existente");
            }
        } while (opcionStock != 0);

        // Guardar los cambios en los arrays
        stockMenus[0] = stockMenuMacha;
        stockMenus[1] = stockMenuRedV;
        stockMenus[2] = stockMenuLlave;
        stockMenus[3] = stockMenuLotus;
        stockMenus[4] = stockMenuBigN;
        stockExtras[0] = stockExtraPatatasTofu;
        stockExtras[1] = stockExtraLatte;
        stockExtras[2] = stockExtraSalsa;
        stockPersonalizados[0] = stockMenuPersonalizado1;
        stockPersonalizados[1] = stockMenuPersonalizado2;
        stockPersonalizados[2] = stockMenuPersonalizado3;
        stockPersonalizados[3] = stockMenuPersonalizado4;
        stockPersonalizados[4] = stockMenuPersonalizado5;
    }
    #endregion

    #region 5 - Estadisticas compra
    static void Estadisticas(List<string> clientes, List<double> totales)
    {
        int operacionesPagadas;
        double recaudacionTotal;
        double pedidoMayorImporte;
        string clienteMayorImporte;

        // Calcular las estadísticas a partir de los pedidos guardados
        operacionesPagadas = totales.Count;
        recaudacionTotal = 0;
        pedidoMayorImporte = 0;
        clienteMayorImporte = "";
        for (int i = 0; i < totales.Count; i++)
        {
            recaudacionTotal += totales[i];
            if (totales[i] > pedidoMayorImporte)
            {
                pedidoMayorImporte = totales[i];
                clienteMayorImporte = clientes[i];
            }
        }

        // stats compra
        Console.WriteLine("======= Estadísticas =======");
        Console.WriteLine($"Número de operaciones pagadas: {operacionesPagadas}");
        Console.WriteLine($"Recaudación total: {recaudacionTotal:F2}€");
        if (operacionesPagadas > 0)
        {
            Console.WriteLine($"Media de gasto por pedido: {recaudacionTotal / operacionesPagadas:F2}€");
            Console.WriteLine($"Pedido de mayor importe: {pedidoMayorImporte:F2}€");
            Console.WriteLine($"Cliente de ese pedido: {clienteMayorImporte}");
        }
        else
        {
            Console.WriteLine("Todavía no hay pedidos pagados.");
        }
    }
    #endregion
}