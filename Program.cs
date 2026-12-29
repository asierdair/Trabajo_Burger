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

// Cantidades  pedido
int menuMatcha = 0;
int menuRedV = 0;
int menuLlave = 0;
int menuLotus = 0;
int menuBigN = 0;
int cantidadPedirCarta;
double priceTotal = 0;
double priceTotalExtras = 0;
int totalMenu = 0;

// Datos del pedido 
string nombreCliente = "";
string direccionCliente = "";
int opcionModalidad;
string nombreModalidad = "";
double suplementoModalidad = 0;
int numeroOperacion = 0;
bool extraPatatasTofu = false, extraLatte = false, extraSalsa = false;

//  descuento 
const string cuponValido = "Mikel2026";
const double porcentajeDescuento = 0.26; // 

// Stock
int stockMenuMacha = 10;
int stockMenuRedV = 10;
int stockMenuLotus = 10;
int stockMenuLlave = 10;
int stockMenuBigN = 10;
int stockMenuPersonalizado1 = 10;
int stockMenuPersonalizado2 = 10;
int stockMenuPersonalizado3 = 10;
int stockMenuPersonalizado4 = 10;
int stockMenuPersonalizado5 = 10;
int stockExtraPatatasTofu = 10;
int stockExtraLatte = 10;
int stockExtraSalsa = 10;

// Nombre, Existen y Desctipcion de menus personalizados
string nombreMenuPersonalizado1 = "", nombreMenuPersonalizado2 = "", nombreMenuPersonalizado3 = "", nombreMenuPersonalizado4 = "", nombreMenuPersonalizado5 = "";
string descripcionMenuPersonalizado1 = "", descripcionMenuPersonalizado2 = "", descripcionMenuPersonalizado3 = "", descripcionMenuPersonalizado4 = "", descripcionMenuPersonalizado5 = "";
bool existeMenuPersonalizado1 = false, existeMenuPersonalizado2 = false, existeMenuPersonalizado3 = false, existeMenuPersonalizado4 = false, existeMenuPersonalizado5 = false;

//  stats
int operacionesPagadas = 0;
double recaudacionTotal = 0;
double pedidoMayorImporte = 0;
string clienteMayorImporte = "";
double cajaEfectivo = 0;
double cajaTarjeta = 0;

// opciones menu
int opcionMenuPrincipial;
int opcionVerCarta;
int opcionPedirCarta;
int opcionStock;
int opcionStockMenu;
int opcionMenuPersonalizado;
int opcionMenuPersonalizadoCrear;
int opcionMenuPersonalizadoEliminar;
int opcionMenuPersonalizadoRenombrar;
#endregion
#region Menu Pricipal
Console.WriteLine("Bienvenido a charca burger app");

do
{
    Console.WriteLine("");
    Console.WriteLine("========Elige una opción==========");
    Console.WriteLine("1 - Mirar Menú");
    Console.WriteLine("2 - Hacer un pedido");
    Console.WriteLine("3 - Crear Menú");
    Console.WriteLine("4 - Gestionar Stock");
    Console.WriteLine("5 - Estadísticas");
    Console.WriteLine("0 - Salir");
    Console.WriteLine("");

    Console.Write("Selecciona una opcion: ");
    opcionMenuPrincipial = int.Parse(Console.ReadLine()!);

   
    switch (opcionMenuPrincipial)
    {
        #region 1 - Mirar Menú
        case 1:
            //  mirar Carta 
            do
            {
                Console.WriteLine("");
                Console.WriteLine("======= Carta =======");
                Console.WriteLine("1 - Menu Matcha");
                Console.WriteLine("2 - Red Velvet");
                Console.WriteLine("3 - Menu Llave acida");
                Console.WriteLine("4 - Menu Lotus");
                Console.WriteLine("5 - Menu Big N");
                if (existeMenuPersonalizado1) Console.WriteLine($"6 - {nombreMenuPersonalizado1}");
                if (existeMenuPersonalizado2) Console.WriteLine($"7 - {nombreMenuPersonalizado2}");
                if (existeMenuPersonalizado3) Console.WriteLine($"8 - {nombreMenuPersonalizado3}");
                if (existeMenuPersonalizado4) Console.WriteLine($"9 - {nombreMenuPersonalizado4}");
                if (existeMenuPersonalizado5) Console.WriteLine($"10 - {nombreMenuPersonalizado5}");
                Console.WriteLine("0 - Volver");

                Console.Write("Selecciona una opcion: ");
                opcionVerCarta = int.Parse(Console.ReadLine()!);

                switch (opcionVerCarta)
                {
                    case 1:
                        Console.WriteLine("Menu Matcha");
                        break;
                    case 2:
                        Console.WriteLine("Red Velvet");
                        break;
                    case 3:
                        Console.WriteLine("Menu Llave acida");
                        break;
                    case 4:
                        Console.WriteLine("Menu Lotus");
                        break;
                    case 5:
                        Console.WriteLine("Menu Big N");
                        break;
                    case 6:
                        if (existeMenuPersonalizado1) Console.WriteLine($"{nombreMenuPersonalizado1}: {descripcionMenuPersonalizado1}");
                        else Console.WriteLine("Opción no existente");
                        break;
                    case 7:
                        if (existeMenuPersonalizado2) Console.WriteLine($"{nombreMenuPersonalizado2}: {descripcionMenuPersonalizado2}");
                        else Console.WriteLine("Opción no existente");
                        break;
                    case 8:
                        if (existeMenuPersonalizado3) Console.WriteLine($"{nombreMenuPersonalizado3}: {descripcionMenuPersonalizado3}");
                        else Console.WriteLine("Opción no existente");
                        break;
                    case 9:
                        if (existeMenuPersonalizado4) Console.WriteLine($"{nombreMenuPersonalizado4}: {descripcionMenuPersonalizado4}");
                        else Console.WriteLine("Opción no existente");
                        break;
                    case 10:
                        if (existeMenuPersonalizado5) Console.WriteLine($"{nombreMenuPersonalizado5}: {descripcionMenuPersonalizado5}");
                        else Console.WriteLine("Opción no existente");
                        break;
                    case 0:
                        Console.WriteLine("Volviendo al menú principal...");
                        break;
                    default:
                        Console.WriteLine("Opción no existente");
                        break;
                }
            } while (opcionVerCarta != 0);
            break;
            #endregion  
        #region 2 - Hacer pedido
        case 2:
            {
                //  Hacer pedido 
                Console.Write("Nombre del cliente: ");
                nombreCliente = Console.ReadLine()!;

                do
                {
                    Console.WriteLine("");
                    Console.WriteLine("======= Lista pedidos =======");
                    Console.WriteLine($"1 - Menu Matcha = {priceMenuMatcha}€");
                    Console.WriteLine($"2 - Red Velvet = {priceMenuRedV}€");
                    Console.WriteLine($"3 - Menu Llave acida = {priceMenuLlave}€");
                    Console.WriteLine($"4 - Menu Lotus = {priceMenuLotus}€");
                    Console.WriteLine($"5 - Menu Big N = {priceMenuBigN}€");
                    if (existeMenuPersonalizado1) Console.WriteLine($"6 - {nombreMenuPersonalizado1} (precio pendiente)");
                    if (existeMenuPersonalizado2) Console.WriteLine($"7 - {nombreMenuPersonalizado2} (precio pendiente)");
                    if (existeMenuPersonalizado3) Console.WriteLine($"8 - {nombreMenuPersonalizado3} (precio pendiente)");
                    if (existeMenuPersonalizado4) Console.WriteLine($"9 - {nombreMenuPersonalizado4} (precio pendiente)");
                    if (existeMenuPersonalizado5) Console.WriteLine($"10 - {nombreMenuPersonalizado5} (precio pendiente)");
                    Console.WriteLine($"11 - Patatas de tofu = {priceExtraPatatasTofu}€");
                    Console.WriteLine($"12 - Bebida Café Latte = {priceExtraLatte}€");
                    Console.WriteLine($"13 - Salsa Secreta Barrigitas = {priceExtraSalsa}€");
                    Console.WriteLine("99 - Acabar pedido");

                    Console.Write("Elige una opción: ");
                    opcionPedirCarta = int.Parse(Console.ReadLine()!);

                    bool opcionDisponible = opcionPedirCarta >= 1 && opcionPedirCarta <= 5;
                    if (opcionPedirCarta == 6) opcionDisponible = existeMenuPersonalizado1;
                    if (opcionPedirCarta == 7) opcionDisponible = existeMenuPersonalizado2;
                    if (opcionPedirCarta == 8) opcionDisponible = existeMenuPersonalizado3;
                    if (opcionPedirCarta == 9) opcionDisponible = existeMenuPersonalizado4;
                    if (opcionPedirCarta == 10) opcionDisponible = existeMenuPersonalizado5;

                    if (opcionPedirCarta >= 11 && opcionPedirCarta <= 13)
                    {
                        // Extras
                        if (opcionPedirCarta == 11)
                        {
                            if (extraPatatasTofu) Console.WriteLine("Ese extra ya está en el pedido (solo se puede añadir una vez)");
                            else if (stockExtraPatatasTofu <= 0) Console.WriteLine("No hay stock de Patatas de tofu");
                            else
                            {
                                extraPatatasTofu = true;
                                Console.WriteLine("Patatas de tofu añadidas al pedido");
                            }
                        }
                        else if (opcionPedirCarta == 12)
                        {
                            if (extraLatte) Console.WriteLine("Ese extra ya está en el pedido (solo se puede añadir una vez)");
                            else if (stockExtraLatte <= 0) Console.WriteLine("No hay stock de Bebida Café Latte");
                            else
                            {
                                extraLatte = true;
                                Console.WriteLine("Bebida Café Latte añadida al pedido");
                            }
                        }
                        else
                        {
                            if (extraSalsa) Console.WriteLine("Ese extra ya está en el pedido (solo se puede añadir una vez)");
                            else if (stockExtraSalsa <= 0) Console.WriteLine("No hay stock de Salsa Secreta Barrigitas");
                            else
                            {
                                extraSalsa = true;
                                Console.WriteLine("Salsa Secreta Barrigitas añadida al pedido");
                            }
                        }
                    }
                    else if (opcionDisponible)
                    {
                        if (opcionPedirCarta >= 6)
                        {
                            Console.WriteLine("Ese menú todavía no tiene precio, no se puede pedir");
                        }
                        else
                        {
                            Console.Write("¿Cuántas unidades? ");
                            cantidadPedirCarta = int.Parse(Console.ReadLine()!);

                            //  Stock disponible 
                            int stockLibre = 0;
                            switch (opcionPedirCarta)
                            {
                                case 1: stockLibre = stockMenuMacha - menuMatcha; break;
                                case 2: stockLibre = stockMenuRedV - menuRedV; break;
                                case 3: stockLibre = stockMenuLlave - menuLlave; break;
                                case 4: stockLibre = stockMenuLotus - menuLotus; break;
                                case 5: stockLibre = stockMenuBigN - menuBigN; break;
                            }

                            if (cantidadPedirCarta <= 0)
                            {
                                Console.WriteLine("Error: la cantidad debe ser mayor que 0.");
                            }
                            else if (cantidadPedirCarta > stockLibre)
                            {
                                Console.WriteLine($"Stock insuficiente. Solo quedan {stockLibre} unidades disponibles");
                            }
                            else
                            {
                                switch (opcionPedirCarta)
                                {
                                    case 1:
                                        menuMatcha += cantidadPedirCarta;
                                        break;
                                    case 2:
                                        menuRedV += cantidadPedirCarta;
                                        break;
                                    case 3:
                                        menuLlave += cantidadPedirCarta;
                                        break;
                                    case 4:
                                        menuLotus += cantidadPedirCarta;
                                        break;
                                    case 5:
                                        menuBigN += cantidadPedirCarta;
                                        break;
                                }
                            }
                        }
                    }
                    else if (opcionPedirCarta != 99)
                    {
                        Console.WriteLine("Opción no existente");
                    }
                } while (opcionPedirCarta != 99);

                // totales para luego
                totalMenu = menuMatcha + menuRedV + menuLlave + menuLotus + menuBigN;
                priceTotal = menuMatcha * priceMenuMatcha + menuRedV * priceMenuRedV + menuLlave * priceMenuLlave + menuLotus * priceMenuLotus + menuBigN * priceMenuBigN;
                priceTotalExtras = (extraPatatasTofu ? priceExtraPatatasTofu : 0) + (extraLatte ? priceExtraLatte : 0) + (extraSalsa ? priceExtraSalsa : 0);

                if (totalMenu == 0 && !extraPatatasTofu && !extraLatte && !extraSalsa)
                {
                    Console.WriteLine("No has añadido ningún menú ni extra al pedido.");
                    break;
                }

                // Como recojer el pedido
                Console.WriteLine("");
                Console.WriteLine("======= Modalidad del pedido =======");
                Console.WriteLine("1 - Recoger en el establecimiento");
                Console.WriteLine("2 - Para llevar");
                Console.WriteLine($"3 - A domicilio (suplemento {suplementoDomicilio}€)");
                do
                {
                    Console.WriteLine("");
                    Console.WriteLine("Elige una opción: ");
                    opcionModalidad = int.Parse(Console.ReadLine()!);
                    if (opcionModalidad < 1 || opcionModalidad > 3) Console.WriteLine("Opción no válida");
                } while (opcionModalidad < 1 || opcionModalidad > 3);

                if (opcionModalidad == 1) nombreModalidad = "Recoger en el establecimiento";
                else if (opcionModalidad == 2) nombreModalidad = "Para llevar";
                else nombreModalidad = "A domicilio";

                direccionCliente = "";
                suplementoModalidad = 0;
                if (opcionModalidad == 3)
                {
                    Console.Write("Dirección de entrega: ");
                    direccionCliente = Console.ReadLine()!;
                    suplementoModalidad = suplementoDomicilio;
                }

                // el maldito tiket
                numeroOperacion++;
                Console.WriteLine();
                Console.WriteLine("============ TICKET DE COMPRA ============");
                Console.WriteLine($"Operación nº: {numeroOperacion}");
                Console.WriteLine($"Cliente: {nombreCliente}");
                Console.WriteLine("------------------------------------------");
                if (menuMatcha > 0)
                    Console.WriteLine($"{menuMatcha} x Menu Matcha ({priceMenuMatcha}€) = {menuMatcha * priceMenuMatcha:F2}€");
                if (menuRedV > 0)
                    Console.WriteLine($"{menuRedV} x Red Velvet ({priceMenuRedV}€) = {menuRedV * priceMenuRedV:F2}€");
                if (menuLlave > 0)
                    Console.WriteLine($"{menuLlave} x Menu Llave acida ({priceMenuLlave}€) = {menuLlave * priceMenuLlave:F2}€");
                if (menuLotus > 0)
                    Console.WriteLine($"{menuLotus} x Menu Lotus ({priceMenuLotus}€) = {menuLotus * priceMenuLotus:F2}€");
                if (menuBigN > 0)
                    Console.WriteLine($"{menuBigN} x Menu Big N ({priceMenuBigN}€) = {menuBigN * priceMenuBigN:F2}€");

                Console.WriteLine("Extras:");
                if (!extraPatatasTofu && !extraLatte && !extraSalsa)
                    Console.WriteLine("  Sin extras");
                if (extraPatatasTofu)
                    Console.WriteLine($"  Patatas de tofu ({priceExtraPatatasTofu}€)");
                if (extraLatte)
                    Console.WriteLine($"  Bebida Café Latte ({priceExtraLatte}€)");
                if (extraSalsa)
                    Console.WriteLine($"  Salsa Secreta Barrigitas ({priceExtraSalsa}€)");

                Console.WriteLine("------------------------------------------");
                Console.WriteLine($"Menús totales: {totalMenu}");
                Console.WriteLine($"Modalidad: {nombreModalidad}");
                if (opcionModalidad == 3)
                    Console.WriteLine($"Dirección: {direccionCliente}");
                Console.WriteLine($"Precio de los productos: {priceTotal:F2}€");
                Console.WriteLine($"Precio de los extras: {priceTotalExtras:F2}€");
                Console.WriteLine($"Subtotal: {priceTotal + priceTotalExtras:F2}€");

                // Cupon descuento
                Console.WriteLine("------------ DESCUENTO -------------------");
                Console.Write("¿Tienes cupón? (Enter para omitir): ");
                string cupon = Console.ReadLine()!.Trim();

                double descuento = 0;
                if (cupon.Equals(cuponValido, StringComparison.OrdinalIgnoreCase))
                {
                    descuento = Math.Round((priceTotal + priceTotalExtras) * porcentajeDescuento, 2);
                    Console.WriteLine($"Cupón {cuponValido} aplicado ({porcentajeDescuento * 100:F0}%)");
                }
                else if (cupon != "")
                {
                    Console.WriteLine("Cupón no válido");
                }
                else
                {
                    Console.WriteLine("Sin cupón");
                }
                Console.WriteLine($"Descuento: -{descuento:F2}€");
                Console.WriteLine($"Suplemento: {suplementoModalidad:F2}€");

                double totalAPagar = Math.Round(priceTotal + priceTotalExtras - descuento + suplementoModalidad, 2);
                Console.WriteLine("------------------------------------------");
                Console.WriteLine($"TOTAL A PAGAR: {totalAPagar:F2}€");
                Console.WriteLine("==========================================");

                // metodo de pago
                int opcionPago;
                do
                {
                    Console.Write("Forma de pago (1 - Efectivo, 2 - Tarjeta): ");
                    opcionPago = int.Parse(Console.ReadLine()!);
                    if (opcionPago != 1 && opcionPago != 2)
                    {
                        Console.WriteLine("Opción no válida");
                    }
                } while (opcionPago != 1 && opcionPago != 2);

                if (opcionPago == 1)
                {
                    // pago metalico
                    double efectivo;
                    do
                    {
                        Console.Write($"Cantidad entregada por el cliente: ");
                        efectivo = double.Parse(Console.ReadLine()!);

                        if (efectivo < totalAPagar)
                        {
                            Console.WriteLine($"Cantidad insuficiente. Faltan {totalAPagar - efectivo:F2}€");
                        }
                    } while (efectivo < totalAPagar);

                    double cambio = Math.Round(efectivo - totalAPagar, 2);
                    Console.WriteLine($"Entregado: {efectivo:F2}€");
                    Console.WriteLine($"Cambio a devolver: {cambio:F2}€");
                    cajaEfectivo += totalAPagar;
                }
                else
                {
                    // tarjeta
                    Console.WriteLine($"Pago con tarjeta: cobro {totalAPagar:F2}€");
                    Console.WriteLine($"Entregado: {totalAPagar:F2}€");
                    Console.WriteLine($"Cambio a devolver: {0:F2}€");
                    cajaTarjeta += totalAPagar;
                }

                Console.WriteLine("==========================================");
                Console.WriteLine($"¡Gracias por tu compra, {nombreCliente}!");

                //stats
                operacionesPagadas++;
                recaudacionTotal += totalAPagar;
                if (totalAPagar > pedidoMayorImporte)
                {
                    pedidoMayorImporte = totalAPagar;
                    clienteMayorImporte = nombreCliente;
                }

                // descontrar stock
                stockMenuMacha -= menuMatcha;
                stockMenuRedV -= menuRedV;
                stockMenuLlave -= menuLlave;
                stockMenuLotus -= menuLotus;
                stockMenuBigN -= menuBigN;
                if (extraPatatasTofu) stockExtraPatatasTofu--;
                if (extraLatte) stockExtraLatte--;
                if (extraSalsa) stockExtraSalsa--;

                // Reset de variable para el menu
                menuMatcha = 0;
                menuRedV = 0;
                menuLlave = 0;
                menuLotus = 0;
                menuBigN = 0;
                cantidadPedirCarta = 0;
                priceTotal = 0;
                priceTotalExtras = 0;
                totalMenu = 0;
                extraPatatasTofu = false;
                extraLatte = false;
                extraSalsa = false;
                nombreCliente = "";
                direccionCliente = "";
                suplementoModalidad = 0;

                break;
            }
        #endregion
        #region 3 - Crear menus
        case 3:
            // ===== Crear menú =====
            do
            {
                Console.WriteLine("====================");
                Console.WriteLine("Creacion de Menus");
                Console.WriteLine("====================");
                Console.WriteLine("1 - Crear nuevo menu");
                Console.WriteLine("2 - Eliminar menu");
                Console.WriteLine("3 - Editar menu (nombre e ingredientes)");
                Console.WriteLine("0 - Volver");

                Console.Write("Elige una opción: ");
                opcionMenuPersonalizado = int.Parse(Console.ReadLine()!);

                switch (opcionMenuPersonalizado)
                {
                    case 1:
                        do
                        {
                            Console.WriteLine("====================");
                            Console.WriteLine("Crear menu");
                            Console.WriteLine("====================");
                            Console.WriteLine("1 - Menu personalizado 1");
                            Console.WriteLine("2 - Menu personalizado 2");
                            Console.WriteLine("3 - Menu personalizado 3");
                            Console.WriteLine("4 - Menu personalizado 4");
                            Console.WriteLine("5 - Menu personalizado 5");
                            Console.WriteLine("0 - Volver");

                            Console.Write("Elige una opción: ");
                            opcionMenuPersonalizadoCrear = int.Parse(Console.ReadLine()!);

                            switch (opcionMenuPersonalizadoCrear)
                            {
                                case 1:
                                    if (existeMenuPersonalizado1)
                                    {
                                        Console.WriteLine($"Ya existe el menu: {nombreMenuPersonalizado1}, si quieres eliminarlo, hazlo desde el menu anterior");
                                    }
                                    else
                                    {
                                        Console.Write("Nombra el menu 1: ");
                                        nombreMenuPersonalizado1 = Console.ReadLine()!;
                                        Console.Write("Describe los ingredientes: ");
                                        descripcionMenuPersonalizado1 = Console.ReadLine()!;
                                        existeMenuPersonalizado1 = true;
                                        Console.WriteLine("Menu creado correctamente");
                                    }
                                    break;

                                case 2:
                                    if (existeMenuPersonalizado2)
                                    {
                                        Console.WriteLine($"Ya existe el menu: {nombreMenuPersonalizado2}, si quieres eliminarlo, hazlo desde el menu anterior");
                                    }
                                    else
                                    {
                                        Console.Write("Nombra el menu 2: ");
                                        nombreMenuPersonalizado2 = Console.ReadLine()!;
                                        Console.Write("Describe los ingredientes: ");
                                        descripcionMenuPersonalizado2 = Console.ReadLine()!;
                                        existeMenuPersonalizado2 = true;
                                        Console.WriteLine("Menu creado correctamente");
                                    }
                                    break;

                                case 3:
                                    if (existeMenuPersonalizado3)
                                    {
                                        Console.WriteLine($"Ya existe el menu: {nombreMenuPersonalizado3}, si quieres eliminarlo, hazlo desde el menu anterior");
                                    }
                                    else
                                    {
                                        Console.Write("Nombra el menu 3: ");
                                        nombreMenuPersonalizado3 = Console.ReadLine()!;
                                        Console.Write("Describe los ingredientes: ");
                                        descripcionMenuPersonalizado3 = Console.ReadLine()!;
                                        existeMenuPersonalizado3 = true;
                                        Console.WriteLine("Menu creado correctamente");
                                    }
                                    break;

                                case 4:
                                    if (existeMenuPersonalizado4)
                                    {
                                        Console.WriteLine($"Ya existe el menu: {nombreMenuPersonalizado4}, si quieres eliminarlo, hazlo desde el menu anterior");
                                    }
                                    else
                                    {
                                        Console.Write("Nombra el menu 4: ");
                                        nombreMenuPersonalizado4 = Console.ReadLine()!;
                                        Console.Write("Describe los ingredientes: ");
                                        descripcionMenuPersonalizado4 = Console.ReadLine()!;
                                        existeMenuPersonalizado4 = true;
                                        Console.WriteLine("Menu creado correctamente");
                                    }
                                    break;

                                case 5:
                                    if (existeMenuPersonalizado5)
                                    {
                                        Console.WriteLine($"Ya existe el menu: {nombreMenuPersonalizado5}, si quieres eliminarlo, hazlo desde el menu anterior");
                                    }
                                    else
                                    {
                                        Console.Write("Nombra el menu 5: ");
                                        nombreMenuPersonalizado5 = Console.ReadLine()!;
                                        Console.Write("Describe los ingredientes: ");
                                        descripcionMenuPersonalizado5 = Console.ReadLine()!;
                                        existeMenuPersonalizado5 = true;
                                        Console.WriteLine("Menu creado correctamente");
                                    }
                                    break;

                                case 0:
                                    break;

                                default:
                                    Console.WriteLine("Opción no existente");
                                    break;
                            }
                        } while (opcionMenuPersonalizadoCrear != 0);
                        break;

                    case 2:
                        do
                        {
                            Console.WriteLine("====================");
                            Console.WriteLine("Eliminar menu");
                            Console.WriteLine("====================");
                            Console.WriteLine("1 - Menu personalizado 1");
                            Console.WriteLine("2 - Menu personalizado 2");
                            Console.WriteLine("3 - Menu personalizado 3");
                            Console.WriteLine("4 - Menu personalizado 4");
                            Console.WriteLine("5 - Menu personalizado 5");
                            Console.WriteLine("0 - Volver");

                            Console.Write("Elige una opción: ");
                            opcionMenuPersonalizadoEliminar = int.Parse(Console.ReadLine()!);

                            switch (opcionMenuPersonalizadoEliminar)
                            {
                                case 1:
                                    if (existeMenuPersonalizado1)
                                    {
                                        existeMenuPersonalizado1 = false;
                                        nombreMenuPersonalizado1 = "";
                                        descripcionMenuPersonalizado1 = "";
                                        Console.WriteLine("Menu eliminado correctamente");
                                    }
                                    else
                                    {
                                        Console.WriteLine("El menu 1 no existe");
                                    }
                                    break;

                                case 2:
                                    if (existeMenuPersonalizado2)
                                    {
                                        existeMenuPersonalizado2 = false;
                                        nombreMenuPersonalizado2 = "";
                                        descripcionMenuPersonalizado2 = "";
                                        Console.WriteLine("Menu eliminado correctamente");
                                    }
                                    else
                                    {
                                        Console.WriteLine("El menu 2 no existe");
                                    }
                                    break;

                                case 3:
                                    if (existeMenuPersonalizado3)
                                    {
                                        existeMenuPersonalizado3 = false;
                                        nombreMenuPersonalizado3 = "";
                                        descripcionMenuPersonalizado3 = "";
                                        Console.WriteLine("Menu eliminado correctamente");
                                    }
                                    else
                                    {
                                        Console.WriteLine("El menu 3 no existe");
                                    }
                                    break;

                                case 4:
                                    if (existeMenuPersonalizado4)
                                    {
                                        existeMenuPersonalizado4 = false;
                                        nombreMenuPersonalizado4 = "";
                                        descripcionMenuPersonalizado4 = "";
                                        Console.WriteLine("Menu eliminado correctamente");
                                    }
                                    else
                                    {
                                        Console.WriteLine("El menu 4 no existe");
                                    }
                                    break;

                                case 5:
                                    if (existeMenuPersonalizado5)
                                    {
                                        existeMenuPersonalizado5 = false;
                                        nombreMenuPersonalizado5 = "";
                                        descripcionMenuPersonalizado5 = "";
                                        Console.WriteLine("Menu eliminado correctamente");
                                    }
                                    else
                                    {
                                        Console.WriteLine("El menu 5 no existe");
                                    }
                                    break;

                                case 0:
                                    break;

                                default:
                                    Console.WriteLine("Opción no existente");
                                    break;
                            }
                        } while (opcionMenuPersonalizadoEliminar != 0);
                        break;

                    case 3:
                        do
                        {
                            Console.WriteLine("====================");
                            Console.WriteLine("Editar menu");
                            Console.WriteLine("====================");
                            Console.WriteLine("1 - Menu personalizado 1");
                            Console.WriteLine("2 - Menu personalizado 2");
                            Console.WriteLine("3 - Menu personalizado 3");
                            Console.WriteLine("4 - Menu personalizado 4");
                            Console.WriteLine("5 - Menu personalizado 5");
                            Console.WriteLine("0 - Volver");

                            Console.Write("Elige una opción: ");
                            opcionMenuPersonalizadoRenombrar = int.Parse(Console.ReadLine()!);

                            switch (opcionMenuPersonalizadoRenombrar)
                            {
                                case 1:
                                    if (existeMenuPersonalizado1)
                                    {
                                        Console.WriteLine($"Ingredientes actuales: {descripcionMenuPersonalizado1}");
                                        Console.Write($"Nuevo nombre para {nombreMenuPersonalizado1}: ");
                                        nombreMenuPersonalizado1 = Console.ReadLine()!;
                                        Console.Write("Nuevos ingredientes: ");
                                        descripcionMenuPersonalizado1 = Console.ReadLine()!;
                                        Console.WriteLine("Menu actualizado correctamente");
                                    }
                                    else
                                    {
                                        Console.WriteLine("El menu 1 no existe");
                                    }
                                    break;

                                case 2:
                                    if (existeMenuPersonalizado2)
                                    {
                                        Console.WriteLine($"Ingredientes actuales: {descripcionMenuPersonalizado2}");
                                        Console.Write($"Nuevo nombre para {nombreMenuPersonalizado2}: ");
                                        nombreMenuPersonalizado2 = Console.ReadLine()!;
                                        Console.Write("Nuevos ingredientes: ");
                                        descripcionMenuPersonalizado2 = Console.ReadLine()!;
                                        Console.WriteLine("Menu actualizado correctamente");
                                    }
                                    else
                                    {
                                        Console.WriteLine("El menu 2 no existe");
                                    }
                                    break;

                                case 3:
                                    if (existeMenuPersonalizado3)
                                    {
                                        Console.WriteLine($"Ingredientes actuales: {descripcionMenuPersonalizado3}");
                                        Console.Write($"Nuevo nombre para {nombreMenuPersonalizado3}: ");
                                        nombreMenuPersonalizado3 = Console.ReadLine()!;
                                        Console.Write("Nuevos ingredientes: ");
                                        descripcionMenuPersonalizado3 = Console.ReadLine()!;
                                        Console.WriteLine("Menu actualizado correctamente");
                                    }
                                    else
                                    {
                                        Console.WriteLine("El menu 3 no existe");
                                    }
                                    break;

                                case 4:
                                    if (existeMenuPersonalizado4)
                                    {
                                        Console.WriteLine($"Ingredientes actuales: {descripcionMenuPersonalizado4}");
                                        Console.Write($"Nuevo nombre para {nombreMenuPersonalizado4}: ");
                                        nombreMenuPersonalizado4 = Console.ReadLine()!;
                                        Console.Write("Nuevos ingredientes: ");
                                        descripcionMenuPersonalizado4 = Console.ReadLine()!;
                                        Console.WriteLine("Menu actualizado correctamente");
                                    }
                                    else
                                    {
                                        Console.WriteLine("El menu 4 no existe");
                                    }
                                    break;

                                case 5:
                                    if (existeMenuPersonalizado5)
                                    {
                                        Console.WriteLine($"Ingredientes actuales: {descripcionMenuPersonalizado5}");
                                        Console.Write($"Nuevo nombre para {nombreMenuPersonalizado5}: ");
                                        nombreMenuPersonalizado5 = Console.ReadLine()!;
                                        Console.Write("Nuevos ingredientes: ");
                                        descripcionMenuPersonalizado5 = Console.ReadLine()!;
                                        Console.WriteLine("Menu actualizado correctamente");
                                    }
                                    else
                                    {
                                        Console.WriteLine("El menu 5 no existe");
                                    }
                                    break;

                                case 0:
                                    break;

                                default:
                                    Console.WriteLine("Opción no existente");
                                    break;
                            }
                        } while (opcionMenuPersonalizadoRenombrar != 0);
                        break;

                    case 0:
                        break;

                    default:
                        Console.WriteLine("Opción no existente");
                        break;
                }
            } while (opcionMenuPersonalizado != 0);
            break;
        #endregion
        #region 4 - Gestion stock
        case 4:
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
            break;
#endregion
        #region 5 - Estadisticas compra
        case 5:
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
            break;
#region 0 - Fin
        case 0:
            // salida con stats
            Console.WriteLine("¡Hasta luego! Gracias por usar charca burger app.");
            Console.WriteLine("============ RESUMEN DE CAJA ============");
            Console.WriteLine($"Operaciones pagadas: {operacionesPagadas}");
            Console.WriteLine($"Cobrado en efectivo: {cajaEfectivo:F2}€");
            Console.WriteLine($"Cobrado con tarjeta: {cajaTarjeta:F2}€");
            Console.WriteLine($"Recaudación total: {recaudacionTotal:F2}€");
            Console.WriteLine("=========================================");
            break;
#endregion
#endregion
        default:
            Console.WriteLine("Opción no válida");
            break;
    }
} while (opcionMenuPrincipial != 0);

#endregion
