using System;
using System.Collections;
using System.Collections.Generic;

class Menu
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

        // Arrays paralelos (la misma posición es el mismo producto)
        string[] nombresMenus = { "Menu Matcha", "Red Velvet", "Menu Llave acida", "Menu Lotus", "Menu Big N" };
        double[] preciosMenus = { priceMenuMatcha, priceMenuRedV, priceMenuLlave, priceMenuLotus, priceMenuBigN };
        int[] stockMenus = { 10, 10, 10, 10, 10 };

        string[] nombresExtras = { "Patatas de tofu", "Bebida Café Latte", "Salsa Secreta Barrigitas" };
        double[] preciosExtras = { priceExtraPatatasTofu, priceExtraLatte, priceExtraSalsa };
        int[] stockExtras = { 10, 10, 10 };

        string[] nombresModalidades = { "Recoger en el establecimiento", "Para llevar", "A domicilio" };
        double[] suplementos = { 0, 0, suplementoDomicilio };

        // Menús personalizados
        string[] nombresPersonalizados = { "", "", "", "", "" };
        string[] descripciones = { "", "", "", "", "" };
        bool[] existen = { false, false, false, false, false };
        int[] stockPersonalizados = { 10, 10, 10, 10, 10 };

        // Datos de los pedidos
        List<string> clientes = new List<string>();
        List<double> totales = new List<double>();
        Dictionary<int, string> justificantes = new Dictionary<int, string>();
        int[,] informe = new int[5, 3];
        double[] caja = { 0, 0 }; // 0 = efectivo, 1 = tarjeta

        // opciones menu
        int opcionMenuPrincipial;
        #endregion

        #region Menu Pricipal
        Console.WriteLine("Bienvenido a charca burger app");

        do
        {
            MostrarMenuPrincipal();
            opcionMenuPrincipial = LeerOpcion("Selecciona una opcion: ", 0, 7);

            switch (opcionMenuPrincipial)
            {
                case 5:
                    MirarMenu(nombresMenus, nombresPersonalizados, descripciones, existen);
                    break;
                case 1:
                    HacerPedido(nombresMenus, preciosMenus, stockMenus, nombresExtras, preciosExtras,
                        stockExtras, nombresModalidades, suplementos, clientes, totales, justificantes, informe, caja);
                    break;
                case 6:
                    CrearMenus(nombresPersonalizados, descripciones, existen);
                    break;
                case 7:
                    GestionStock(nombresMenus, stockMenus, nombresExtras, stockExtras,
                        nombresPersonalizados, stockPersonalizados);
                    break;
                case 2:
                    Estadisticas(clientes, totales);
                    break;
                case 3:
                    MostrarHistorial(clientes, totales, justificantes);
                    break;
                case 4:
                    MostrarInforme(informe, nombresMenus, nombresModalidades);
                    break;
                case 0:
                    Fin(totales, caja);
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

    static int LeerEntero(string mensaje)
    {
        return int.Parse(LeerTextoObligatorio(mensaje));
    }

    static int LeerOpcion(string mensaje, int minimo, int maximo)
    {
        int opcion = LeerEntero(mensaje);
        while (opcion < minimo || opcion > maximo)
        {
            Console.WriteLine("Opción no válida");
            opcion = LeerEntero(mensaje);
        }
        return opcion;
    }

    static void MostrarMenuPrincipal()
    {
        Console.WriteLine("\n========Elige una opción==========");
        Console.WriteLine("1 - Hacer un pedido");
        Console.WriteLine("2 - Resumen de la sesión");
        Console.WriteLine("3 - Historial");
        Console.WriteLine("4 - Informe de actividad");
        Console.WriteLine("5 - Mirar Menú");
        Console.WriteLine("6 - Crear Menú");
        Console.WriteLine("7 - Gestionar Stock");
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

    #region 5 - Mirar Menú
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

    #region 1 - Hacer pedido
    static void HacerPedido(string[] nombresMenus, double[] preciosMenus, int[] stockMenus,
        string[] nombresExtras, double[] preciosExtras, int[] stockExtras,
        string[] nombresModalidades, double[] suplementos,
        List<string> clientes, List<double> totales, Dictionary<int, string> justificantes, int[,] informe, double[] caja)
    {
        string nombreCliente = LeerTextoObligatorio("Nombre del cliente: ");

        int menu = ElegirMenu(nombresMenus, preciosMenus);
        if (stockMenus[menu] <= 0)
        {
            Console.WriteLine("No hay stock de ese menú.");
            return;
        }
        int cantidad = LeerOpcion($"¿Cuántas unidades? (máximo {stockMenus[menu]}): ", 1, stockMenus[menu]);
        double priceTotal = preciosMenus[menu] * cantidad;

        ArrayList extrasElegidos = ElegirExtras(nombresExtras, preciosExtras, stockExtras, priceTotal);
        double priceTotalExtras = SumarExtras(extrasElegidos, preciosExtras);

        int modalidad = ElegirModalidad(nombresModalidades, suplementos);
        string direccionCliente = "";
        if (modalidad == 2)
        {
            direccionCliente = LeerTextoObligatorio("Dirección de entrega: ");
        }

        string cupon = LeerTexto("¿Tienes cupón? (Enter para omitir): ");
        double descuento = CalcularDescuento(priceTotal + priceTotalExtras, cupon);
        double totalAPagar = CalcularTotal(preciosMenus[menu], cantidad, extrasElegidos, preciosExtras,
            descuento, suplementos[modalidad]);

        string ticket = $"\n{cantidad} x {nombresMenus[menu]} = {priceTotal:F2}€\nExtras:\n";
        if (extrasElegidos.Count == 0)
        {
            ticket += "  Sin extras\n";
        }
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
        double cambio = CalcularCambio(entregado, totalAPagar);

        // Guardar el pedido
        int numeroOperacion = totales.Count + 1;
        string justificante = PrepararJustificante(numeroOperacion, nombreCliente, nombresModalidades[modalidad],
            direccionCliente, ticket, entregado, cambio);
        RegistrarPedido(nombreCliente, totalAPagar, justificante, clientes, totales, justificantes);
        informe[menu, modalidad]++;
        caja[opcionPago - 1] += totalAPagar;
        stockMenus[menu] -= cantidad;
        foreach (int i in extrasElegidos)
        {
            stockExtras[i]--;
        }

        Console.WriteLine(justificante);
    }

    static double CalcularCambio(double entregado, double totalAPagar)
    {
        return Math.Round(entregado - totalAPagar, 2);
    }

    static void RegistrarPedido(string cliente, double total, string justificante,
        List<string> clientes, List<double> totales, Dictionary<int, string> justificantes)
    {
        clientes.Add(cliente);
        totales.Add(total);
        justificantes.Add(totales.Count, justificante);
    }

    static int ElegirMenu(string[] nombresMenus, double[] preciosMenus)
    {
        Console.WriteLine("\n======= Lista pedidos =======");
        MostrarCatalogo(nombresMenus, preciosMenus);
        return LeerOpcion("Elige un menú: ", 1, nombresMenus.Length) - 1;
    }

    static int ElegirModalidad(string[] nombresModalidades, double[] suplementos)
    {
        Console.WriteLine("\n======= Modalidad del pedido =======");
        MostrarCatalogo(nombresModalidades, suplementos);
        return LeerOpcion("Elige una opción: ", 1, nombresModalidades.Length) - 1;
    }

    static double CalcularTotal(double precioMenu, int cantidad, ArrayList extrasElegidos,
        double[] preciosExtras, double descuento, double suplemento)
    {
        double total = precioMenu * cantidad + SumarExtras(extrasElegidos, preciosExtras);
        return Math.Round(total - descuento + suplemento, 2);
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

    #region 6 - Crear menus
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

    #region 7 - Gestion stock
    static void GestionStock(string[] nombresMenus, int[] stockMenus, string[] nombresExtras,
        int[] stockExtras, string[] nombresPersonalizados, int[] stockPersonalizados)
    {
        int opcionStock = LeerOpcion("Stock de: 1 - Menús, 2 - Extras, 3 - Personalizados, 0 - Volver: ", 0, 3);
        if (opcionStock == 1)
        {
            CambiarStock(nombresMenus, stockMenus);
        }
        else if (opcionStock == 2)
        {
            CambiarStock(nombresExtras, stockExtras);
        }
        else if (opcionStock == 3)
        {
            CambiarStock(nombresPersonalizados, stockPersonalizados);
        }
    }

    static void CambiarStock(string[] nombres, int[] stock)
    {
        for (int i = 0; i < nombres.Length; i++)
        {
            Console.WriteLine($"{i + 1} - {nombres[i]} ---{stock[i]} Restantes");
        }
        int producto = LeerOpcion("Elige un producto: ", 1, nombres.Length) - 1;
        if (nombres[producto] == "")
        {
            Console.WriteLine("Ese hueco está vacío.");
            return;
        }

        int accion = LeerOpcion("1 - Agregar, 2 - Restar, 0 - Volver: ", 0, 2);
        if (accion == 1)
        {
            stock[producto] += LeerOpcion("Cantidad a agregar: ", 0, 1000);
        }
        else if (accion == 2)
        {
            stock[producto] -= LeerOpcion("Cantidad a restar: ", 0, stock[producto]);
        }
    }
    #endregion

    #region 2 - Estadisticas compra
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

    #region 3 - Historial
    static void MostrarHistorial(List<string> clientes, List<double> totales,
        Dictionary<int, string> justificantes)
    {
        if (totales.Count == 0)
        {
            Console.WriteLine("El historial está vacío.");
            return;
        }

        Console.WriteLine("======= Historial =======");
        for (int i = 0; i < totales.Count; i++)
        {
            Console.WriteLine($"Nº {i + 1} - {clientes[i]} - {totales[i]:F2}€");
        }

        int numero = LeerEntero("Número de pedido (0 para volver): ");
        if (numero == 0)
        {
            return;
        }
        if (justificantes.ContainsKey(numero))
        {
            Console.WriteLine(justificantes[numero]);
        }
        else
        {
            Console.WriteLine("No existe ese pedido.");
        }
    }
    #endregion

    #region 4 - Informe de actividad
    static void MostrarInforme(int[,] informe, string[] nombresMenus, string[] nombresModalidades)
    {
        int totalSesion = 0;
        Console.WriteLine("======= Pedidos por menú y modalidad =======");
        for (int f = 0; f < informe.GetLength(0); f++)
        {
            int totalMenu = 0;
            Console.WriteLine(nombresMenus[f]);
            for (int c = 0; c < informe.GetLength(1); c++)
            {
                Console.WriteLine($"  {nombresModalidades[c]}: {informe[f, c]}");
                totalMenu += informe[f, c];
            }
            Console.WriteLine($"  Total del menú: {totalMenu}");
            totalSesion += totalMenu;
        }

        Console.WriteLine("--- Totales por modalidad ---");
        for (int c = 0; c < informe.GetLength(1); c++)
        {
            int totalModalidad = 0;
            for (int f = 0; f < informe.GetLength(0); f++)
            {
                totalModalidad += informe[f, c];
            }
            Console.WriteLine($"{nombresModalidades[c]}: {totalModalidad}");
        }
        Console.WriteLine($"Total de la sesión: {totalSesion}");
    }
    #endregion

    #region 0 - Fin
    static void Fin(List<double> totales, double[] caja)
    {
        double recaudacionTotal = 0;
        foreach (double total in totales)
        {
            recaudacionTotal += total;
        }

        // salida con stats
        Console.WriteLine("¡Hasta luego! Gracias por usar charca burger app.");
        Console.WriteLine("============ RESUMEN DE CAJA ============");
        Console.WriteLine($"Operaciones pagadas: {totales.Count}");
        Console.WriteLine($"Cobrado en efectivo: {caja[0]:F2}€");
        Console.WriteLine($"Cobrado con tarjeta: {caja[1]:F2}€");
        Console.WriteLine($"Recaudación total: {recaudacionTotal:F2}€");
        Console.WriteLine("=========================================");
    }
    #endregion
}
