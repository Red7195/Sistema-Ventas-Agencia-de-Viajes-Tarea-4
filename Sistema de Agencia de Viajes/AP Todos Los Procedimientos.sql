/*
--Verifica si existen los pasajes.

create procedure sp_existePasaje
@idPasaje INT
as
Begin
	Begin Try
		Select COUNT(idPasaje)
		From Pasaje
		Where idPasaje=@idPasaje;
	End Try
	Begin Catch
		Print -1;
	End Catch
End;

exec sp_existePasaje 10;

--Permite Agregar un Pasaje y si el Cliente es extranjero se le descuenta el IVA (ya que ellos no pagan.)

Create Procedure sp_agregaPasaje
@idPasaje INT, @PrecioUnitario DECIMAL(10,2), @Estado VARCHAR(20), @idCliente INT, @idEjecutivo INT
as
Begin
    Begin Try
        Declare @TipoCliente VARCHAR(20);
        Select @TipoCliente = TipoCliente From Cliente Where idCliente = @idCliente;

        Declare @PrecioFinal DECIMAL(10,2);
        If @TipoCliente = 'Nacional'
            Set @PrecioFinal = @PrecioUnitario; -- se guarda con IVA
        Else
            Set @PrecioFinal = @PrecioUnitario - (@PrecioUnitario * (19.0/119.0)); -- se descuenta IVA

        Insert Into Pasaje (idPasaje, PrecioUnitario, Estado, idCliente, idEjecutivo)
        Values (@idPasaje, @PrecioFinal, @Estado, @idCliente, @idEjecutivo);
    End Try
    Begin Catch
        Print -1;
    End Catch
End;



exec sp_agregaPasaje 13, 124200, 'Reservado', 13, 1;

--Permite Actualizar el estado de un pasaje (Vendido, Reservado o Cancelado.)

Create Procedure sp_actualizaEstadoPasaje
@idPasaje INT, @Estado VARCHAR(20)
as
Begin
	Begin Try
		Update Pasaje 
		set estado = @Estado
		Where idPasaje = @idPasaje;
	End Try
	Begin Catch
		Print -1;
	End Catch
End

exec sp_actualizaEstadoPasaje 12, 'Vendido'; 

--Permite Eliminar una Columna de Pasaje. 

Create Procedure sp_eliminaPasaje
@idPasaje INT
as
Begin
	Begin Try
		Delete From Pasaje 
		Where idPasaje = @idPasaje;
	End Try
	Begin Catch
		Print -1;
	End Catch
End

exec sp_eliminaPasaje 300;

--Permite Consultar Por Un Pasaje en Especifico

Create Procedure sp_consultarPasaje
@idPasaje INT
as
Begin
	Begin Try
		Select * 
		From Pasaje 
		Where idPasaje = @idPasaje;
	End Try
	Begin Catch
		Print -1;
	End Catch
End

exec sp_consultarPasaje 2;

--Permite Consultar Todos Los Pasajes.

Create Procedure sp_consultarTodosLosPasajes
as
Begin
	Begin Try
		Select * 
		From Pasaje;
	End Try
	Begin Catch
		Print -1;
	End Catch
End

exec sp_consultarTodosLosPasajes;

--Permite Calcular y Mostrar El Requerimiento de la Cantidad de Ventas.

Create Procedure sp_cantidadVentas
as
Begin
	Begin Try
		
		Select *
		From (
			Select 
				Case p.Estado
					When 'Vendido' Then 'Vendidos'
					When 'Reservado' Then 'Reserva'
					When 'Cancelado' Then 'Cancelados'
				End As Estado,
				Sum(Case When c.TipoCliente = 'Nacional' Then 1 Else 0 End) As Nacionales,
				Sum(Case When c.TipoCliente = 'Internacional' Then 1 Else 0 End) As Internacionales,
				Count(*) As Total,
				Concat(
					Cast(Count(*) * 100.0 / (Select Count(*) From Pasaje) As Decimal(10,2)),
					'%'
				) As '%'
			From Pasaje p
			Join Cliente c On p.idCliente = c.idCliente
			Group By p.Estado

			Union All

			Select 
				'Total' As Estado,
				Sum(Case When c.TipoCliente = 'Nacional' Then 1 Else 0 End),
				Sum(Case When c.TipoCliente = 'Internacional' Then 1 Else 0 End),
				Count(*),
				Concat('100.00', '%')
			From Pasaje p
			Join Cliente c On p.idCliente = c.idCliente
		) As t

		Order By Case t.Estado
					When 'Vendidos' Then 1
					When 'Reserva' Then 2
					When 'Cancelados' Then 3
					When 'Total' Then 4
				  End;

	End Try
	Begin Catch
		Print -1;
	End Catch
End

exec sp_cantidadVentas; 


-- Permite Mostrar la Cantidad de Ingresos Basandose en el Requerimiento.

Create Procedure sp_ingresosVentas
as
Begin
	Begin Try
		
		Select *
		From (
			Select 
				Case p.Estado
					When 'Vendido' Then 'Vendidos'
					When 'Reservado' Then 'Reserva'
					When 'Cancelado' Then 'Cancelados'
				End As Estado,
				Concat('$', Format(Round(Sum(Case When c.TipoCliente = 'Nacional' Then p.PrecioUnitario Else 0 End), 0), 'N0')) As Nacionales,
				Concat('$', Format(Round(Sum(Case When c.TipoCliente = 'Internacional' Then p.PrecioUnitario Else 0 End), 0), 'N0')) As Internacionales,
				Concat('$', Format(Round(Sum(p.PrecioUnitario), 0), 'N0')) As Total,
				Concat(
					Cast(Sum(p.PrecioUnitario) * 100.0 / (Select Sum(PrecioUnitario) From Pasaje) As Decimal(10,2)),
					'%'
				) As '%'
			From Pasaje p
			Join Cliente c On p.idCliente = c.idCliente
			Group By p.Estado

			Union All

			Select 
				'Total' As Estado,
				Concat('$', Format(Round(Sum(Case When c.TipoCliente = 'Nacional' Then p.PrecioUnitario Else 0 End), 0), 'N0')),
				Concat('$', Format(Round(Sum(Case When c.TipoCliente = 'Internacional' Then p.PrecioUnitario Else 0 End), 0), 'N0')),
				Concat('$', Format(Round(Sum(p.PrecioUnitario), 0), 'N0')),
				Concat('100.00', '%')
			From Pasaje p
			Join Cliente c On p.idCliente = c.idCliente
		) As t

		Order By Case t.Estado
					When 'Vendidos' Then 1
					When 'Reserva' Then 2
					When 'Cancelados' Then 3
					When 'Total' Then 4
				  End;

	End Try
	Begin Catch
		Print -1;
	End Catch
End

exec sp_ingresosVentas; 