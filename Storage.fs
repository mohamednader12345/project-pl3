namespace CinemaReservation
open System
open System.IO

module Storage =
    let filePath = "tickets.txt"
    let serializeTicket (ticket: Ticket) : string =
        sprintf
            "%s|%s|%s|%d|%d|%s"
            ticket.TicketId
            (ticket.CustomerName.Replace("|", " "))
            (ticket.Showtime.Replace("|", " "))
            ticket.Row
            ticket.Column
            ticket.BookedAt

    let deserializeTicket (line: string) : Ticket option =
        match line.Split('|') with
        | [| id; name; showtime; rowStr; colStr; bookedAt |] ->
            match Int32.TryParse(rowStr), Int32.TryParse(colStr) with
            | (true, r), (true, c) ->
                Some
                    { TicketId = id
                      CustomerName = name
                      Showtime = showtime
                      Row = r
                      Column = c
                      BookedAt = bookedAt }
            | _ -> None
        | _ -> None

    let saveTicketToFile (ticket: Ticket) : Result<unit, string> =
        try
            let recordLine = serializeTicket ticket + Environment.NewLine
            File.AppendAllText(filePath, recordLine)
            Ok()
        with
        | ex -> Error(sprintf "File Error: %s" ex.Message)

    let loadSavedTickets () : Ticket list =
        if File.Exists(filePath) then
            File.ReadAllLines(filePath)
            |> Array.toList
            |> List.choose deserializeTicket
        else
            []

    let readAllTicketsSummary () : string =
        match loadSavedTickets () with
        | [] -> "No tickets have been saved yet."
        | tickets ->
            tickets
            |> List.map (fun t ->
                sprintf
                    "Ticket ID: %s | Name: %s | Seat: (Row %d, Col %d) | Show: %s | Date: %s"
                    t.TicketId
                    t.CustomerName
                    t.Row
                    t.Column
                    t.Showtime
                    t.BookedAt)
            |> String.concat Environment.NewLine