
# import os
# import webbrowser

# birthday_html = """
# <!DOCTYPE html>
# <html>
# <head>
#     <title>Happy Birthday!</title>

#     <style>
#         body {
#             background: linear-gradient(135deg, #ff758c, #ff7eb3, #a18cd1);
#             height: 100vh;
#             display: flex;
#             justify-content: center;
#             align-items: center;
#             text-align: center;
#             font-family: Arial;
#             overflow: hidden;
#             margin: 0;
#         }

#         .container {
#             background: white;
#             padding: 40px;
#             border-radius: 25px;
#             box-shadow: 0 0 30px rgba(0,0,0,0.3);
#             animation: zoom 2s infinite alternate;
#             z-index: 2;
#         }

#         h1 {
#             color: #ff4081;
#             font-size: 40px;
#         }

#         p {
#             color: #555;
#             font-size: 20px;
#         }

#         .cake {
#             font-size: 80px;
#         }

#         .heart {
#             font-size: 35px;
#             animation: beat 0.8s infinite alternate;
#         }

#         .balloon {
#             position: absolute;
#             bottom: -100px;
#             font-size: 50px;
#             animation: fly 6s infinite ease-in;
#         }

#         .b1 { left: 10%; }
#         .b2 { left: 30%; animation-delay: 2s; }
#         .b3 { left: 70%; animation-delay: 1s; }
#         .b4 { left: 90%; animation-delay: 3s; }

#         @keyframes zoom {
#             from { transform: scale(1); }
#             to { transform: scale(1.05); }
#         }

#         @keyframes beat {
#             from { transform: scale(1); }
#             to { transform: scale(1.4); }
#         }

#         @keyframes fly {
#             from { bottom: -100px; }
#             to { bottom: 110%; }
#         }
#     </style>
# </head>

# <body>

#     <div class="balloon b1">🎈</div>
#     <div class="balloon b2">🎈</div>
#     <div class="balloon b3">🎈</div>
#     <div class="balloon b4">🎈</div>

#     <div class="container">

#         <div class="cake">🎂</div>

#         <h1>Happy Birthday Nitu!</h1>

#         <p>Wishing you a day filled with happiness,</p>
#         <p>love, laughter and beautiful memories!</p>

#         <p>May all your dreams come true.</p>

#         <div class="heart">❤️ 💖 ❤️</div>

#         <h2>Have a Wonderful Birthday! 🎉</h2>

#     </div>

# </body>
# </html>
# """

# file_name = "birthday_wish.html"

# with open(file_name, "w", encoding="utf-8") as file:
#     file.write(birthday_html)

# print("Birthday Wish Created Successfully!")

# webbrowser.open("file://" + os.path.abspath(file_name))

# print("Enjoy the Birthday Celebration! 🎂")


import os
import webbrowser

birthday_html = """
<!DOCTYPE html>
<html>
<head>
    <title>Happy Birthday Nitu</title>

    <style>
        body {
            margin: 0;
            height: 100vh;
            overflow: hidden;
            display: flex;
            justify-content: center;
            align-items: center;
            font-family: Arial;
            background: linear-gradient(135deg, #141e30, #493267, #9b4d80);
            color: white;
        }

        .container {
            text-align: center;
            z-index: 2;
        }

        h1 {
            color: #ffb6d5;
            font-size: 45px;
        }

        button {
            padding: 15px 35px;
            border: none;
            border-radius: 30px;
            background: #ff4f91;
            color: white;
            font-size: 20px;
            cursor: pointer;
            box-shadow: 0 0 20px pink;
        }

        button:hover {
            background: #ff1978;
            transform: scale(1.1);
        }

        #birthday {
            display: none;
            animation: appear 2s ease;
        }

        .cake {
            font-size: 90px;
        }

        .message {
            font-size: 22px;
            color: #ffe0ef;
            line-height: 1.6;
        }

        .stars {
            position: fixed;
            inset: 0;
            pointer-events: none;
            background-image:
                radial-gradient(2px 2px at 20px 30px, white, transparent),
                radial-gradient(2px 2px at 100px 150px, #fff1a8, transparent),
                radial-gradient(3px 3px at 200px 80px, white, transparent),
                radial-gradient(2px 2px at 300px 200px, pink, transparent),
                radial-gradient(2px 2px at 400px 100px, white, transparent);
            background-size: 450px 300px;
            animation: starFlow 8s linear infinite;
            opacity: 0;
        }

        .stars.show {
            opacity: 1;
        }

        @keyframes starFlow {
            from {
                background-position: 0 0;
            }
            to {
                background-position: 450px 600px;
            }
        }

        @keyframes appear {
            from {
                opacity: 0;
                transform: scale(0.5);
            }
            to {
                opacity: 1;
                transform: scale(1);
            }
        }

        .balloon {
            position: fixed;
            bottom: -100px;
            font-size: 45px;
            animation: float 8s linear infinite;
            opacity: 0;
        }

        .balloon.show {
            opacity: 1;
        }

        @keyframes float {
            from {
                transform: translateY(0);
            }
            to {
                transform: translateY(-120vh);
            }
        }

        .b1 { left: 10%; }
        .b2 { left: 30%; animation-delay: 2s; }
        .b3 { left: 70%; animation-delay: 1s; }
        .b4 { left: 90%; animation-delay: 3s; }

    </style>
</head>

<body>

    <div class="stars" id="stars"></div>

    <div class="balloon b7" id="b7">🎈</div>
    <div class="balloon b2" id="b2">🎈</div>
    # <div class="balloon b3" id="b3">🎈</div>
    # <div class="balloon b4" id="b4">🎈</div>

    <div class="container" id="welcome">

        <h1>🎉 A Special Day! 🎉</h1>

        <p>Someone special has a birthday today!</p>

        <button onclick="celebrate()">
            Click to Celebrate ❤️
        </button>

    </div>

    <div class="container" id="birthday">

        <div class="cake">🎂</div>

        <h1>Welcome Nitu! ❤️</h1>

        <h2>🎉 HAPPY BIRTHDAY 🎉</h2>

        <div class="message">
            May your life shine like the stars! ✨<br>
            May your dreams come true! 🌸<br>
            May happiness follow you everywhere! 💖
        </div>

        <h1>Keep Smiling! 😊</h1>

        <div style="font-size: 40px;">
            ❤️ 💕 🌹 🎂 💖
        </div>

    </div>

    <script>

        function celebrate() {

            document.getElementById("welcome").style.display = "none";

            document.getElementById("birthday").style.display = "block";

            document.getElementById("stars").classList.add("show");

            document.querySelectorAll(".balloon").forEach(
                balloon => balloon.classList.add("show")
            );

        }

    </script>

</body>
</html>
"""

file_name = "birthday_wish.html"

with open(file_name, "w", encoding="utf-8") as file:
    file.write(birthday_html)

print("Birthday Website Created Successfully!")

webbrowser.open("file://" + os.path.abspath(file_name))

print("Welcome Nitu! Happy Birthday! ❤️")
