$(document).ready(function () {
  // Highlight the active link
    const currentPath = window.location.pathname.toLowerCase();

    $(".nav-bar a").each(function () {
        const href = $(this).attr("href")?.toLowerCase();
        if (href && currentPath === href) {
            $(this).addClass("active");
        }
    });

  // Toggle navbar on hamburger click
  const $hamburger = $(".hamburger");
  const $navBar = $(".nav-bar");
  if ($hamburger.length && $navBar.length) {
    $hamburger.on("click", function () {
      $navBar.toggleClass("active");
    });
  }

  // FAQ Sections
  $(".fre-question").on("click", function () {
    const $question = $(this);
    const isActive = $question.hasClass("active");

    // Close all questions and reset icons to plus
    $(".fre-question").removeClass("active").each(function () {
      const $icon = $(this).find(".arrow");
      if ($icon.length) {
        $icon.attr("src", "../Icons/plus-solid.svg");
      }
    });
    // Open the clicked question and change its icon to minus
    if (!isActive) {
      $question.addClass("active");
      const $icon = $question.find(".down-arrow");
      if ($icon.length) {
        $icon.attr("src", "../Icons/minus-solid.svg"); 
      }
    }
  });


    // Minimal script for Contact page's CAPTCHA
    const form = document.getElementById("contact-form");
    const captchaImage = document.getElementById("captcha-image");
    const captchaInput = document.getElementById("captcha");
    const refreshCaptchaButton = document.getElementById("refresh-captcha");
    const captchaError = document.getElementById("captcha-error");
    let currentCaptcha = "";

    if (form && captchaImage && refreshCaptchaButton && captchaInput) {
        function generateCaptcha() {
            const chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            let result = "";
            for (let i = 0; i < 6; i++) {
                result += chars.charAt(Math.floor(Math.random() * chars.length));
            }
            return result;
        }

        function refreshCaptcha() {
            currentCaptcha = generateCaptcha();
            captchaImage.src = `https://dummyimage.com/150x50/000/fff&text=${currentCaptcha}`;
        }

        // Load captcha on page load
        refreshCaptcha();

        // Reset button
        refreshCaptchaButton.addEventListener("click", (e) => {
            e.preventDefault();
            refreshCaptcha();
            captchaError.style.display = "none";
        });

        // Check captcha on submit
        form.addEventListener("submit", (e) => {
            captchaError.style.display = "none";
            // If captcha typed in doesn't match, block form submission
            if (captchaInput.value.trim() !== currentCaptcha) {
                e.preventDefault();
                captchaError.textContent = "Incorrect CAPTCHA. Please try again.";
                captchaError.style.display = "block";
            }
            // else let the form post to the server for validation
        });
    }




  // Customization Panel Logic
  const customizeIcon = document.getElementById("customize-icon");
  const customizationPanel = document.getElementById("customization-panel");
  const increaseFontButton = document.getElementById("increase-font");
  const decreaseFontButton = document.getElementById("decrease-font");
  const darkModeButton = document.getElementById("dark-mode");
  const lightModeButton = document.getElementById("light-mode");
  const resetPreferencesButton = document.getElementById("reset-preferences");

  const fontSizeStages = [12, 14, 16, 18, 20];
  let currentFontStage = 2;

  function applyFontSize(stage) {
    document.documentElement.style.fontSize = `${fontSizeStages[stage]}px`;
    localStorage.setItem("fontStage", stage);
  }

  if (customizeIcon && customizationPanel) {
    customizeIcon.addEventListener("click", () => {
      const isVisible = customizationPanel.classList.contains("visible");

      if (isVisible) {
        customizationPanel.classList.remove("visible");
        customizationPanel.classList.add("hidden");
        setTimeout(() => (customizationPanel.style.display = "none"), 400);
      } else {
        customizationPanel.style.display = "block";
        customizationPanel.classList.remove("hidden");
        customizationPanel.classList.add("visible");
      }
    });

    increaseFontButton?.addEventListener("click", () => {
      if (currentFontStage < fontSizeStages.length - 1) {
        currentFontStage++;
        applyFontSize(currentFontStage);
      }
    });

    decreaseFontButton?.addEventListener("click", () => {
      if (currentFontStage > 0) {
        currentFontStage--;
        applyFontSize(currentFontStage);
      }
    });

    darkModeButton?.addEventListener("click", () => {
      document.body.classList.add("dark-mode");
      document.body.classList.remove("light-mode");
      localStorage.setItem("theme", "dark");
    });

    lightModeButton?.addEventListener("click", () => {
      document.body.classList.add("light-mode");
      document.body.classList.remove("dark-mode");
      localStorage.setItem("theme", "light");
    });

    resetPreferencesButton?.addEventListener("click", () => {
      localStorage.removeItem("fontStage");
      localStorage.removeItem("theme");
      currentFontStage = 2;
      applyFontSize(currentFontStage);
      document.body.classList.remove("dark-mode", "light-mode");
      alert("Preferences reset to default!");
    });

    const savedFontStage = parseInt(localStorage.getItem("fontStage"), 10);
    if (!isNaN(savedFontStage) && fontSizeStages[savedFontStage] !== undefined) {
      currentFontStage = savedFontStage;
      applyFontSize(currentFontStage);
    }

    const savedTheme = localStorage.getItem("theme");
    if (savedTheme === "dark") {
      document.body.classList.add("dark-mode");
    } else if (savedTheme === "light") {
      document.body.classList.add("light-mode");
    }
  }
});











