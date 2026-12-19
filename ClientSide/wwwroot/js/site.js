$(function ()
{
	$("body").on("click", ".input__kids", function()
	{
		var seatId = $(this).attr("data-id");
		$(".label__kids[data-id=" + seatId + "]").toggleClass("unselected selected");
	});

    $("body").on("click", "img", function ()
    {
        var filmId = $(this).attr("data-film-id");
        console.log(filmId);
        /*
        $.ajax(
            {
                type: "GET",
                url: "../Film/SetFilm",
                dataType: "json",
                async: false,
                success: function (response) {
                },
                error: function (xml) { alert("error") }
            });
            */
    });

    $.ajax(
        {
            type: "GET",
            url: "../Home/GetSeats",
            dataType: "json",
            async:false,
            success: function(response)
            {
                var content = "";
                var rowsCount = response[0].rowsCount;
                var placesCount = response[0].placesCount;
                for (var i = 1; i <= rowsCount; i++)
                {
                    for (var j = 1; j <= placesCount; j++)
                    {
                        content +=
                            '<label data-id="' + i + '_' + j + '" class="label__kids unselected" for="a">' +
                            '<input data-id="' + i + '_' + j + '" class="input__kids" type="checkbox" value="' + i + '_' + j + '" name="selectedSeats[]" id="a">' +
                            '</label>';
                    }
                    content += '<br>';
                }

                content += '<input type="submit" />';

                $("#rows_and_places").html(content);
            },
            error: function(xml) { alert("error") }
        });

    $.ajax(
        {
            type: "GET",
            url: "../Home/GetOccupiedSeats",
            dataType: "json",
            async: false,
            success: function (response)
            {
                console.log(response);
                var length = response.length;

                for (var i = 0; i < length; i++)
                {
                    $('.label__kids[data-id="' + response[i].row + '_' + response[i].place + '"]').addClass("selected");
                    $('.label__kids[data-id="' + response[i].row + '_' + response[i].place + '"]').removeClass("unselected");

                    $('.input__kids[value=' + response[i].row + '_' + response[i].place + ']').prop('checked', true);
                }
            },
            error: function (xml) { alert("error") }
        });
})