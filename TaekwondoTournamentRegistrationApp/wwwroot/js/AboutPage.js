     const lenis = new Lenis({
        })
    const splitTypes = document.querySelectorAll('.AboutTitle')

    splitTypes.forEach((char, i) => {

    const text = new SplitType(char, { types: 'chars, words' })

        gsap.from(text.chars, {
scrollTrigger:
    {
    trigger: char,
    start: 'top 80%',
                end: 'top 20%',
                scrub: false,
                markers: false,
            },
            opacity: 0,
            stagger: 0.07,
            scale: 1.4,
        })
    })

    ScrollTrigger.matchMedia({
    "(min-width: 1000px)": function() {
        const titleText = new SplitType.create('#target')

            gsap.from(titleText.chars, {
        scrollTrigger:
            {
            trigger: titleText.words[0],
                    start: 'top 50%',
                    end: 'top 80%',
                    scrub: false,
                    markers: false,
                },
                opacity: 0,
                stagger: 0.23,
                delay: 1.4,
            })


            const leftIntros = document.querySelectorAll('.ArriveLeft')

            leftIntros.forEach((element, i) => {

            gsap.from(element, {
            scrollTrigger:
                {
                trigger: element,
                        start: 'top 90%',
                        end: 'top 60%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    stagger: 0.1,
                    scale: 1,
                    x: -120,
                })
            })

            const bottomLeftRotateIntros = document.querySelectorAll('.Arrive-BottomLeft-Rotate')

            bottomLeftRotateIntros.forEach((element, i) => {

            gsap.from(element, {
            scrollTrigger:
                {
                trigger: element,
                        start: 'top 90%',
                        end: 'top 60%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    stagger: 0.1,
                    scale: 1,
                    x: -220,
                    y: 300,
                    rotation: 45,
                })
            })

            const bottomRightRotateIntros = document.querySelectorAll('.Arrive-BottomRight-Rotate')

            bottomRightRotateIntros.forEach((element, i) => {

    gsap.from(element, {
    scrollTrigger:
        {
        trigger: element,
                        start: 'top 90%',
                        end: 'top 60%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    stagger: 0.1,
                    scale: 1,
                    x: 220,
                    y: 300,
                    rotation: -45,
                })
            })

            const topLeftRotateIntros = document.querySelectorAll('.Arrive-TopLeft-Rotate')

            topLeftRotateIntros.forEach((element, i) => {

    gsap.from(element, {
    scrollTrigger:
        {
        trigger: element,
                        start: 'top 50%',
                        end: 'bottom 60%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    stagger: 0.1,
                    scale: 1,
                    x: -220,
                    y: -150,
                    rotation: 45,
                })
            })

            const topRightRotateIntros = document.querySelectorAll('.Arrive-TopRight-Rotate')

            topRightRotateIntros.forEach((element, i) => {

    gsap.from(element, {
    scrollTrigger:
        {
        trigger: element,
                        start: 'top 50%',
                        end: 'bottom 60%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    stagger: 0.1,
                    scale: 1,
                    x: 220,
                    y: -150,
                    rotation: -45,
                })
            })

            const leftTitleSlides = document.querySelectorAll('.TitleSlideLeft')

            leftTitleSlides.forEach((element, i) => {

    gsap.from(element, {
    scrollTrigger:
        {
        trigger: element,
                        start: 'top 60%',
                        end: 'bottom 50%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    stagger: 0.1,
                    scale: 1,
                    x: -120,
                    duration: 1.1,
                })
            })
            const rightTitleSlides = document.querySelectorAll('.TitleSlideRight')

            rightTitleSlides.forEach((element, i) => {

    gsap.from(element, {
    scrollTrigger:
        {
        trigger: element,
                        start: 'top 60%',
                        end: 'bottom 50%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    stagger: 0.1,
                    scale: 1,
                    x: 120,
                    duration: 1.1,
                })
            })



            const rightIntros = document.querySelectorAll('.ArriveRight')

            rightIntros.forEach((element, i) => {

    gsap.from(element, {
    scrollTrigger:
        {
        trigger: element,
                        start: 'top 90%',
                        end: 'top 60%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    stagger: 0.1,
                    scale: 1,
                    x: 120,
                })
            })

            const bottomIntros = document.querySelectorAll('.ArriveBottom')

            bottomIntros.forEach((element, i) => {

    gsap.from(element, {
    scrollTrigger:
        {
        trigger: element,
                        start: 'top 90%',
                        end: 'top 60%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    stagger: 0.1,
                    scale: 1,
                    y: -120,
                })
            })

            const topIntros = document.querySelectorAll('.ArriveTop')

            topIntros.forEach((element, i) => {

    gsap.from(element, {
    scrollTrigger:
        {
        trigger: element,
                        start: 'top 80%',
                        end: 'bottom 20%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    scale: 0.7,
                    y: -150,
                })
            })

            // Fix mobile version
            ScrollTrigger.observe({
trigger: 'body',
                type: "touch,pointer", // comma-delimited list of what to listen for ("wheel,touch,scroll,pointer")
                onUp: () => { ScrollTrigger.update(); },
            });
        },
        "(max-width: 500px)": function() { // -----------MOBILE TRIGGER DEFINITIONS----------
    const titleText = new SplitType.create('#target')

            gsap.from(titleText.chars, {
    scrollTrigger:
        {
        trigger: titleText.words[0],
                    start: 'top 50%',
                    end: 'top 80%',
                    scrub: false,
                    markers: false,
                },
                opacity: 0,
                stagger: 0.23,
                delay: 1.4,
            })


            const leftIntros = document.querySelectorAll('.ArriveLeft')

            leftIntros.forEach((element, i) => {

                gsap.from(element, {
                scrollTrigger:
                    {
                    trigger: element,
                        end: 'bottom 50%',
                        start: 'top 100%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    stagger: 0.1,
                    scale: 1,
                    x: -120,
                })
            })

            const bottomLeftRotateIntros = document.querySelectorAll('.Arrive-BottomLeft-Rotate')

            bottomLeftRotateIntros.forEach((element, i) => {

    gsap.from(element, {
    scrollTrigger:
        {
        trigger: element,
                        end: 'bottom 50%',
                        start: 'top 100%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    stagger: 0.1,
                    scale: 1,
                    x: -220,
                    y: -150,
                    rotation: 45,
                })
            })

            const bottomRightRotateIntros = document.querySelectorAll('.Arrive-BottomRight-Rotate')

            bottomRightRotateIntros.forEach((element, i) => {

    gsap.from(element, {
    scrollTrigger:
        {
        trigger: element,
                        end: 'bottom 50%',
                        start: 'top 100%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    stagger: 0.1,
                    scale: 1,
                    x: 220,
                    y: -150,
                    rotation: -45,
                })
            })

            const topLeftRotateIntros = document.querySelectorAll('.Arrive-TopLeft-Rotate')

            topLeftRotateIntros.forEach((element, i) => {

    gsap.from(element, {
    scrollTrigger:
        {
        trigger: element,
                        end: 'bottom 50%',
                        start: 'top 100%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    stagger: 0.1,
                    scale: 1,
                    x: -220,
                    y: -150,
                    rotation: 45,
                })
            })

            const topRightRotateIntros = document.querySelectorAll('.Arrive-TopRight-Rotate')

            topRightRotateIntros.forEach((element, i) => {

    gsap.from(element, {
    scrollTrigger:
        {
        trigger: element,
                        end: 'bottom 50%',
                        start: 'top 100%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    stagger: 0.1,
                    scale: 1,
                    x: 220,
                    y: -150,
                    rotation: -45,
                })
            })

            const leftTitleSlides = document.querySelectorAll('.TitleSlideLeft')

            leftTitleSlides.forEach((element, i) => {

    gsap.from(element, {
    scrollTrigger:
        {
        trigger: element,
                        end: 'bottom 50%',
                        start: 'top 100%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    stagger: 0.1,
                    scale: 1,
                    x: -120,
                    duration: 1.1,
                })
            })
            const rightTitleSlides = document.querySelectorAll('.TitleSlideRight')

            rightTitleSlides.forEach((element, i) => {

    gsap.from(element, {
    scrollTrigger:
        {
        trigger: element,
                        end: 'bottom 50%',
                        start: 'top 100%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    stagger: 0.1,
                    scale: 1,
                    x: 120,
                    duration: 1.1,
                })
            })



            const rightIntros = document.querySelectorAll('.ArriveRight')

            rightIntros.forEach((element, i) => {

    gsap.from(element, {
    scrollTrigger:
        {
        trigger: element,
                        end: 'bottom 50%',
                        start: 'top 100%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    stagger: 0.1,
                    scale: 1,
                    x: 120,
                })
            })

            const bottomIntros = document.querySelectorAll('.ArriveBottom')

            bottomIntros.forEach((element, i) => {

    gsap.from(element, {
    scrollTrigger:
        {
        trigger: element,
                        end: 'bottom 50%',
                        start: 'top 100%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    stagger: 0.1,
                    scale: 1,
                    y: -120,
                })
            })

            const topIntros = document.querySelectorAll('.ArriveTop')

            topIntros.forEach((element, i) => {

    gsap.from(element, {
    scrollTrigger:
        {
        trigger: element,
                        end: 'bottom 50%',
                        start: 'top 100%',
                        scrub: true,
                        markers: false,
                    },
                    opacity: 0,
                    scale: 0.7,
                    y: -150,
                })
            })

            // Fix mobile version
            ScrollTrigger.observe({
trigger: 'body',
                type: "touch,pointer", // comma-delimited list of what to listen for ("wheel,touch,scroll,pointer")
                onUp: () => { ScrollTrigger.update(); },
            });
        },
        "all": function() { // COMMON TRIGGERS
                            // ScrollTriggers created here aren't associated with a particular media query,
                            // so they persist.
}

    });

     function raf(time) {
        lenis.raf(time)
        requestAnimationFrame(raf)
    }
    requestAnimationFrame(raf)
